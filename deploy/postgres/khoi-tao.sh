#!/bin/sh
# Khoi tao PostgreSQL (csdl.md CSDL-01, CSDL-26; GD2-TK-01). Chay bang tai khoan quan tri (superuser), idempotent:
# chay lai an toan khi module them schema (them ten vao CAC_SCHEMA). Khong tao bang, khong tao quyen tren bang da ton tai
# (tranh tra lai UPDATE/DELETE tren bang nhat ky sau khi migration NhatKy da thu hoi, CSDL-26).
# CHUA LAM (hoan co can cu, NK-14): REVOKE UPDATE, DELETE, TRUNCATE cho role ung dung tren bang nhat_ky_* va trigger chan sua/xoa thuoc migration
# cua module NhatKy (GD3-NHATKY-01), vi bang chua ton tai o GD 2. Default privileges o day cap DML cho moi schema ke ca nhat_ky.
# Script chi bao dam: chay lai khong tra lai quyen da thu hoi tren bang da co.
#
# Bon role (tien to MA_DU_AN, mac dinh baseauth):
#   <maduan>_so_huu      NOLOGIN, so huu schema module va doi tuong trong do
#   <maduan>_migration   LOGIN, thanh vien role so huu, moi doi tuong migration tao thuoc role so huu (ALTER ROLE ... SET role)
#   <maduan>_ung_dung    LOGIN, chi SELECT/INSERT/UPDATE/DELETE bang schema module, khong DDL
#   <maduan>_sao_luu     LOGIN, thanh vien pg_read_all_data
#
# Dau vao (bien moi truong; mat khau >= 32 ky tu, KHONG truyen qua tham so dong lenh):
#   MAT_KHAU_MIGRATION, MAT_KHAU_UNG_DUNG, MAT_KHAU_SAO_LUU
#   MA_DU_AN (tuy chon), CAC_SCHEMA (tuy chon, danh sach cach nhau dau phay; mac dinh 8 module he thong, DT-DB-02)
#   Ket noi: PGHOST/PGPORT/PGUSER/PGDATABASE/PGPASSWORD; trong docker-entrypoint-initdb.d dung POSTGRES_USER/POSTGRES_DB.
# Ten tuy chon cua tung bien co the doi bang them hau to _FILE (doc mat khau tu tep, vi du secret Docker).
set -eu

doc_tep_hoac_bien() {
  ten="$1"
  eval "gia_tri=\${$ten:-}"
  eval "tep=\${${ten}_FILE:-}"
  if [ -n "$tep" ]; then
    [ -r "$tep" ] || { echo "khoi-tao: khong doc duoc tep ${ten}_FILE=$tep" >&2; return 1; }
    gia_tri=$(cat "$tep")
  fi
  if [ -z "$gia_tri" ]; then
    echo "khoi-tao: thieu $ten hoac ${ten}_FILE" >&2
    return 1
  fi
  printf '%s' "$gia_tri"
}

MAT_KHAU_MIGRATION=$(doc_tep_hoac_bien MAT_KHAU_MIGRATION)
MAT_KHAU_UNG_DUNG=$(doc_tep_hoac_bien MAT_KHAU_UNG_DUNG)
MAT_KHAU_SAO_LUU=$(doc_tep_hoac_bien MAT_KHAU_SAO_LUU)
MA_DU_AN="${MA_DU_AN:-baseauth}"
CAC_SCHEMA="${CAC_SCHEMA:-dinh_danh,phan_quyen,to_chuc,nhat_ky,cau_hinh,thong_bao,tep_tin,tac_vu_nen}"
export MAT_KHAU_MIGRATION MAT_KHAU_UNG_DUNG MAT_KHAU_SAO_LUU MA_DU_AN CAC_SCHEMA

PGUSER="${PGUSER:-${POSTGRES_USER:-}}"
PGDATABASE="${PGDATABASE:-${POSTGRES_DB:-}}"
[ -z "$PGUSER" ] || export PGUSER
[ -z "$PGDATABASE" ] || export PGDATABASE

psql --no-psqlrc --set ON_ERROR_STOP=1 --quiet <<'SQLEOF'
\getenv ma_du_an MA_DU_AN
\getenv cac_schema CAC_SCHEMA
\getenv mat_khau_migration MAT_KHAU_MIGRATION
\getenv mat_khau_ung_dung MAT_KHAU_UNG_DUNG
\getenv mat_khau_sao_luu MAT_KHAU_SAO_LUU

-- Mat khau khong duoc vao nhat ky may chu (ke ca khi lenh loi).
SET log_statement = 'none';
SET log_min_error_statement = 'panic';
SET password_encryption = 'scram-sha-256';

-- Kiem dau vao: ma du an, ten schema, do dai mat khau (CSDL-26: >= 32 ky tu). Khoi DO la chuoi dollar-quoted nen psql
-- khong thay the bien ben trong: truyen qua tham so phien (khoitao.*).
SELECT set_config('khoitao.ma_du_an', :'ma_du_an', false) AS a,
       set_config('khoitao.cac_schema', :'cac_schema', false) AS b,
       set_config('khoitao.do_dai_mat_khau_min',
                  least(length(:'mat_khau_migration'), length(:'mat_khau_ung_dung'), length(:'mat_khau_sao_luu'))::text, false) AS c \gset bo_

DO $kiem$
DECLARE
  s text;
BEGIN
  IF current_setting('khoitao.ma_du_an') !~ '^[a-z][a-z0-9]{0,15}$' THEN
    RAISE EXCEPTION 'MA_DU_AN khong hop le (chu thuong lien, toi da 16 ky tu)';
  END IF;
  FOREACH s IN ARRAY string_to_array(current_setting('khoitao.cac_schema'), ',') LOOP
    IF s !~ '^[a-z][a-z0-9_]{0,62}$' OR s IN ('public', 'pg_catalog', 'information_schema') THEN
      RAISE EXCEPTION 'ten schema khong hop le: %', s;
    END IF;
  END LOOP;
  IF current_setting('khoitao.do_dai_mat_khau_min')::int < 32 THEN
    RAISE EXCEPTION 'mat khau role phai >= 32 ky tu (CSDL-26)';
  END IF;
END
$kiem$;

SELECT :'ma_du_an' || '_so_huu' AS vai_tro_so_huu,
       :'ma_du_an' || '_migration' AS vai_tro_migration,
       :'ma_du_an' || '_ung_dung' AS vai_tro_ung_dung,
       :'ma_du_an' || '_sao_luu' AS vai_tro_sao_luu,
       current_database() AS csdl \gset

-- Role (CSDL-26). Tao neu chua co, roi dat thuoc tinh moi lan chay.
SELECT format('CREATE ROLE %I', r) FROM unnest(ARRAY[:'vai_tro_so_huu', :'vai_tro_migration', :'vai_tro_ung_dung', :'vai_tro_sao_luu']) AS r
 WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = r) \gexec

ALTER ROLE :"vai_tro_so_huu" WITH NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS NOREPLICATION;
ALTER ROLE :"vai_tro_migration" WITH LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS NOREPLICATION PASSWORD :'mat_khau_migration';
ALTER ROLE :"vai_tro_ung_dung" WITH LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS NOREPLICATION PASSWORD :'mat_khau_ung_dung';
ALTER ROLE :"vai_tro_sao_luu" WITH LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS NOREPLICATION PASSWORD :'mat_khau_sao_luu';

-- Role migration la thanh vien role so huu; doi tuong no tao thuoc role so huu nen ALTER DEFAULT PRIVILEGES FOR ROLE <so huu> ap dung.
GRANT :"vai_tro_so_huu" TO :"vai_tro_migration" WITH INHERIT TRUE, SET TRUE;
ALTER ROLE :"vai_tro_migration" SET role = :"vai_tro_so_huu";
GRANT pg_read_all_data TO :"vai_tro_sao_luu";

-- Tham so role ung dung (CSDL-26, API-18).
ALTER ROLE :"vai_tro_ung_dung" SET statement_timeout = '30s';
ALTER ROLE :"vai_tro_ung_dung" SET idle_in_transaction_session_timeout = '60s';
ALTER ROLE :"vai_tro_ung_dung" SET lock_timeout = '10s';

-- Khoa public va CSDL (CSDL-01); extension cho phep do script tao, khong do migration (KTB-DL-04).
REVOKE CREATE ON SCHEMA public FROM PUBLIC;
REVOKE ALL ON DATABASE :"csdl" FROM PUBLIC;
GRANT CONNECT ON DATABASE :"csdl" TO :"vai_tro_migration", :"vai_tro_ung_dung", :"vai_tro_sao_luu";
CREATE EXTENSION IF NOT EXISTS btree_gist SCHEMA public;

-- Ham tao sau: khong mac dinh cho PUBLIC thuc thi; chi role ung dung (moi schema) duoc EXECUTE.
ALTER DEFAULT PRIVILEGES FOR ROLE :"vai_tro_so_huu" REVOKE EXECUTE ON FUNCTIONS FROM PUBLIC;

-- Schema module thuoc role so huu; quyen role ung dung tren doi tuong tao sau (CSDL-26).
SELECT format('CREATE SCHEMA IF NOT EXISTS %I AUTHORIZATION %I', s, :'vai_tro_so_huu') FROM unnest(string_to_array(:'cac_schema', ',')) AS s \gexec
SELECT format('ALTER SCHEMA %I OWNER TO %I', s, :'vai_tro_so_huu') FROM unnest(string_to_array(:'cac_schema', ',')) AS s \gexec
SELECT format('REVOKE ALL ON SCHEMA %I FROM PUBLIC', s) FROM unnest(string_to_array(:'cac_schema', ',')) AS s \gexec
SELECT format('GRANT USAGE ON SCHEMA %I TO %I', s, :'vai_tro_ung_dung') FROM unnest(string_to_array(:'cac_schema', ',')) AS s \gexec
SELECT format('ALTER DEFAULT PRIVILEGES FOR ROLE %I IN SCHEMA %I GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO %I',
              :'vai_tro_so_huu', s, :'vai_tro_ung_dung') FROM unnest(string_to_array(:'cac_schema', ',')) AS s \gexec
SELECT format('ALTER DEFAULT PRIVILEGES FOR ROLE %I IN SCHEMA %I GRANT USAGE, SELECT ON SEQUENCES TO %I',
              :'vai_tro_so_huu', s, :'vai_tro_ung_dung') FROM unnest(string_to_array(:'cac_schema', ',')) AS s \gexec
SELECT format('ALTER DEFAULT PRIVILEGES FOR ROLE %I IN SCHEMA %I GRANT EXECUTE ON FUNCTIONS TO %I',
              :'vai_tro_so_huu', s, :'vai_tro_ung_dung') FROM unnest(string_to_array(:'cac_schema', ',')) AS s \gexec
SQLEOF

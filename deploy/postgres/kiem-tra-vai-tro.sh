#!/usr/bin/env bash
# Kiem chung that script khoi-tao.sh tren PostgreSQL tam (GD2-TK-01, CSDL-01, CSDL-26): dung container, chay script nhu docker-entrypoint-initdb.d,
# gia lap migration (role migration tao bang), roi khang dinh quyen tung role. Thoat != 0 khi bat ky khang dinh sai.
# Dung: deploy/postgres/kiem-tra-vai-tro.sh [image]   (mac dinh image postgres trong deploy/compose.yaml)
set -euo pipefail
export MSYS_NO_PATHCONV=1

thu_muc="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
if [ -n "${1:-}" ]; then
  anh="$1"
else
  anh="$(sed -n 's/^[[:space:]]*image:[[:space:]]*\(postgres:[^[:space:]]*\)[[:space:]]*$/\1/p' "$thu_muc/../compose.yaml" | head -n1)"
fi
[ -n "$anh" ] || { echo "khong xac dinh duoc image postgres" >&2; exit 2; }
duong_dan_script="$thu_muc/khoi-tao.sh"
if command -v cygpath >/dev/null 2>&1; then duong_dan_script="$(cygpath -m "$duong_dan_script")"; fi

ten="khoi-tao-kiem-tra-$$"
ngau_nhien() { head -c 96 /dev/urandom | base64 | tr -dc 'A-Za-z0-9' | head -c 40; }
huy() { docker rm -f "$ten" >/dev/null 2>&1 || true; }
trap huy EXIT

sai=0
kiem() { # kiem <mo ta> <lenh...>: lenh phai thanh cong
  local mo_ta="$1"; shift
  if "$@" >/dev/null 2>&1; then echo "  dat: $mo_ta"; else echo "  SAI: $mo_ta"; sai=$((sai + 1)); fi
}
tu_choi() { # tu_choi <mo ta> <lenh...>: lenh phai that bai
  local mo_ta="$1"; shift
  if "$@" >/dev/null 2>&1; then echo "  SAI (dang le bi tu choi): $mo_ta"; sai=$((sai + 1)); else echo "  dat: $mo_ta"; fi
}
sql() { # sql <role> <cau lenh>
  docker exec -i "$ten" psql --no-psqlrc -U "$1" -d baseauth -v ON_ERROR_STOP=1 -qAt -c "$2"
}
gia_tri() { sql "$1" "$2" | tr -d '[:space:]'; }
bang() { # bang <role> <cau lenh> <gia tri mong doi>
  test "$(gia_tri "$1" "$2")" = "$3"
}

echo "Image: $anh"
docker run -d --name "$ten" \
  -e POSTGRES_PASSWORD="$(ngau_nhien)" -e POSTGRES_DB=baseauth \
  -e MAT_KHAU_MIGRATION="$(ngau_nhien)" -e MAT_KHAU_UNG_DUNG="$(ngau_nhien)" -e MAT_KHAU_SAO_LUU="$(ngau_nhien)" \
  -v "$duong_dan_script:/docker-entrypoint-initdb.d/10-khoi-tao.sh:ro" "$anh" >/dev/null

for _ in $(seq 1 90); do
  if docker logs "$ten" 2>&1 | grep -q 'PostgreSQL init process complete'; then break; fi
  if [ "$(docker inspect -f '{{.State.Running}}' "$ten")" != "true" ]; then docker logs "$ten" >&2; echo "container dung som" >&2; exit 1; fi
  sleep 1
done
for _ in $(seq 1 60); do docker exec "$ten" pg_isready -U postgres -d baseauth >/dev/null 2>&1 && break; sleep 1; done
if docker logs "$ten" 2>&1 | grep -qi 'ERROR'; then docker logs "$ten" >&2; echo "script khoi tao bao loi" >&2; exit 1; fi

echo "Role (CSDL-26)"
kiem "bon role ton tai" bang postgres "SELECT count(*) FROM pg_roles WHERE rolname IN ('baseauth_so_huu','baseauth_migration','baseauth_ung_dung','baseauth_sao_luu')" 4
kiem "so huu NOLOGIN, con lai LOGIN" bang postgres "SELECT string_agg(rolname || ':' || rolcanlogin, ',' ORDER BY rolname) FROM pg_roles WHERE rolname LIKE 'baseauth\_%'" "baseauth_migration:true,baseauth_sao_luu:true,baseauth_so_huu:false,baseauth_ung_dung:true"
kiem "khong role nao SUPERUSER/CREATEDB/CREATEROLE/BYPASSRLS/REPLICATION" bang postgres "SELECT count(*) FROM pg_roles WHERE rolname LIKE 'baseauth\_%' AND (rolsuper OR rolcreatedb OR rolcreaterole OR rolbypassrls OR rolreplication)" 0
kiem "mat khau luu dang scram-sha-256" bang postgres "SELECT count(*) FROM pg_authid WHERE rolname LIKE 'baseauth\_%' AND rolcanlogin AND rolpassword LIKE 'SCRAM-SHA-256\$%'" 3
kiem "role ung dung statement_timeout 30s" bang baseauth_ung_dung "SHOW statement_timeout" 30s
kiem "role ung dung idle_in_transaction_session_timeout 60s" bang baseauth_ung_dung "SHOW idle_in_transaction_session_timeout" 1min
kiem "role ung dung lock_timeout 10s" bang baseauth_ung_dung "SHOW lock_timeout" 10s
kiem "role ung dung khong la thanh vien role so huu" bang postgres "SELECT pg_has_role('baseauth_ung_dung','baseauth_so_huu','member')" f
kiem "role migration la thanh vien role so huu" bang postgres "SELECT pg_has_role('baseauth_migration','baseauth_so_huu','member')" t
kiem "role sao luu la thanh vien pg_read_all_data" bang postgres "SELECT pg_has_role('baseauth_sao_luu','pg_read_all_data','member')" t

echo "Schema, extension, public (CSDL-01)"
kiem "tam schema module thuoc role so huu" bang postgres "SELECT count(*) FROM pg_namespace WHERE nspname IN ('dinh_danh','phan_quyen','to_chuc','nhat_ky','cau_hinh','thong_bao','tep_tin','tac_vu_nen') AND nspowner = 'baseauth_so_huu'::regrole" 8
kiem "pg_extension chi plpgsql va btree_gist" bang postgres "SELECT string_agg(extname, ',' ORDER BY extname) FROM pg_extension" "btree_gist,plpgsql"
tu_choi "role ung dung CREATE TABLE public.x" sql baseauth_ung_dung "CREATE TABLE public.x (id int)"
tu_choi "role migration CREATE TABLE public.x" sql baseauth_migration "CREATE TABLE public.x (id int)"
tu_choi "role ung dung CREATE TABLE trong schema module" sql baseauth_ung_dung "CREATE TABLE phan_quyen.x (id int)"

echo "Gia lap migration (role migration). Bang/ham nhat_ky la GIA LAP do test tu tao, khong trigger that: chi chung minh script khong tra lai quyen da thu hoi, KHONG chung minh NK-14 (kiem voi bang + trigger that o GD3-NHATKY-01)"
sql baseauth_migration "
  CREATE TABLE phan_quyen.vai_tro (id serial PRIMARY KEY, ten text NOT NULL);
  CREATE TABLE phan_quyen.__ef_migrations_history (migration_id text PRIMARY KEY, product_version text NOT NULL);
  CREATE TABLE nhat_ky.nhat_ky_kiem_toan (id serial PRIMARY KEY, noi_dung text NOT NULL);
  CREATE TABLE nhat_ky.nhat_ky_an_ninh (id serial PRIMARY KEY, noi_dung text NOT NULL);
  CREATE TABLE nhat_ky.outbox (id serial PRIMARY KEY, noi_dung text NOT NULL);
  CREATE FUNCTION nhat_ky.chan_sua_xoa() RETURNS trigger LANGUAGE plpgsql AS \$\$ BEGIN RAISE EXCEPTION 'chi them'; END \$\$;
  CREATE INDEX ON phan_quyen.vai_tro (ten);
  REVOKE UPDATE, DELETE, TRUNCATE ON nhat_ky.nhat_ky_kiem_toan, nhat_ky.nhat_ky_an_ninh FROM baseauth_ung_dung;
  INSERT INTO phan_quyen.__ef_migrations_history VALUES ('1', '10.0.0');
" >/dev/null
kiem "doi tuong do migration tao thuoc role so huu" bang postgres "SELECT count(*) FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace WHERE n.nspname IN ('phan_quyen','nhat_ky') AND c.relkind IN ('r','S') AND c.relowner <> 'baseauth_so_huu'::regrole" 0

echo "Role ung dung (CSDL-26)"
kiem "SELECT/INSERT/UPDATE/DELETE bang schema module" sql baseauth_ung_dung "INSERT INTO phan_quyen.vai_tro (ten) VALUES ('a'); SELECT * FROM phan_quyen.vai_tro; UPDATE phan_quyen.vai_tro SET ten = 'b'; DELETE FROM phan_quyen.vai_tro"
kiem "dung duoc sequence (nextval)" sql baseauth_ung_dung "SELECT nextval('phan_quyen.vai_tro_id_seq')"
kiem "SELECT __ef_migrations_history" sql baseauth_ung_dung "SELECT * FROM phan_quyen.__ef_migrations_history"
kiem "bang nhat ky: SELECT va INSERT" sql baseauth_ung_dung "INSERT INTO nhat_ky.nhat_ky_kiem_toan (noi_dung) VALUES ('x'); INSERT INTO nhat_ky.nhat_ky_an_ninh (noi_dung) VALUES ('x'); SELECT * FROM nhat_ky.nhat_ky_kiem_toan"
tu_choi "bang nhat ky kiem toan: UPDATE" sql baseauth_ung_dung "UPDATE nhat_ky.nhat_ky_kiem_toan SET noi_dung = 'y'"
tu_choi "bang nhat ky an ninh: DELETE" sql baseauth_ung_dung "DELETE FROM nhat_ky.nhat_ky_an_ninh"
tu_choi "bang nhat ky: TRUNCATE" sql baseauth_ung_dung "TRUNCATE nhat_ky.nhat_ky_kiem_toan"
kiem "bang khac cua nhat_ky van du DML (outbox)" sql baseauth_ung_dung "INSERT INTO nhat_ky.outbox (noi_dung) VALUES ('x'); UPDATE nhat_ky.outbox SET noi_dung = 'y'; DELETE FROM nhat_ky.outbox"
kiem "EXECUTE ham schema nhat_ky" bang postgres "SELECT has_function_privilege('baseauth_ung_dung', 'nhat_ky.chan_sua_xoa()', 'EXECUTE')" t
kiem "PUBLIC khong EXECUTE ham moi (role sao luu khong goi duoc)" bang postgres "SELECT has_function_privilege('baseauth_sao_luu', 'nhat_ky.chan_sua_xoa()', 'EXECUTE')" f
tu_choi "TRUNCATE bang schema module" sql baseauth_ung_dung "TRUNCATE phan_quyen.vai_tro"
tu_choi "tao chi muc (DDL)" sql baseauth_ung_dung "CREATE INDEX ON phan_quyen.vai_tro (id)"
tu_choi "tao trigger" sql baseauth_ung_dung "CREATE TRIGGER t BEFORE INSERT ON phan_quyen.vai_tro EXECUTE FUNCTION nhat_ky.chan_sua_xoa()"
kiem "khong co quyen REFERENCES" bang postgres "SELECT has_table_privilege('baseauth_ung_dung', 'phan_quyen.vai_tro', 'REFERENCES')" f
kiem "khong co quyen TRIGGER" bang postgres "SELECT has_table_privilege('baseauth_ung_dung', 'phan_quyen.vai_tro', 'TRIGGER')" f

echo "Role sao luu (CSDL-26)"
kiem "SELECT moi bang" sql baseauth_sao_luu "SELECT * FROM phan_quyen.vai_tro; SELECT * FROM nhat_ky.nhat_ky_kiem_toan"
tu_choi "INSERT bi tu choi" sql baseauth_sao_luu "INSERT INTO phan_quyen.vai_tro (ten) VALUES ('z')"
kiem "pg_dump bang role sao luu" docker exec "$ten" pg_dump -U baseauth_sao_luu -d baseauth --schema-only -f /tmp/schema.sql

echo "Chay lai script (idempotent, khong tra lai quyen da thu hoi o bang nhat ky)"
docker cp "$duong_dan_script" "$ten:/tmp/khoi-tao.sh"
kiem "script chay lai khong loi, them schema moi" docker exec -e MAT_KHAU_MIGRATION="$(ngau_nhien)" -e MAT_KHAU_UNG_DUNG="$(ngau_nhien)" -e MAT_KHAU_SAO_LUU="$(ngau_nhien)" -e POSTGRES_USER=postgres -e POSTGRES_DB=baseauth -e CAC_SCHEMA="dinh_danh,phan_quyen,to_chuc,nhat_ky,cau_hinh,thong_bao,tep_tin,tac_vu_nen,du_an_mau" "$ten" sh /tmp/khoi-tao.sh
kiem "schema moi duoc tao va thuoc role so huu" bang postgres "SELECT count(*) FROM pg_namespace WHERE nspname = 'du_an_mau' AND nspowner = 'baseauth_so_huu'::regrole" 1
tu_choi "sau chay lai: UPDATE bang nhat ky van bi tu choi" sql baseauth_ung_dung "UPDATE nhat_ky.nhat_ky_kiem_toan SET noi_dung = 'y'"
kiem "sau chay lai: public khong co bang, view, view vat chat hoa, bang phan vung" bang postgres "SELECT count(*) FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace WHERE n.nspname = 'public' AND c.relkind IN ('r','v','m','p')" 0

echo "Tu choi dau vao sai"
tu_choi "mat khau ngan (< 32 ky tu) bi tu choi" docker exec -e MAT_KHAU_MIGRATION=ngan -e MAT_KHAU_UNG_DUNG="$(ngau_nhien)" -e MAT_KHAU_SAO_LUU="$(ngau_nhien)" -e POSTGRES_USER=postgres -e POSTGRES_DB=baseauth "$ten" sh /tmp/khoi-tao.sh
tu_choi "thieu mat khau bi tu choi" docker exec -e MAT_KHAU_MIGRATION= -e MAT_KHAU_UNG_DUNG="$(ngau_nhien)" -e MAT_KHAU_SAO_LUU="$(ngau_nhien)" -e POSTGRES_USER=postgres -e POSTGRES_DB=baseauth "$ten" sh /tmp/khoi-tao.sh
tu_choi "ma du an sai (chu hoa) bi tu choi" docker exec -e MA_DU_AN=BaseAuth -e MAT_KHAU_MIGRATION="$(ngau_nhien)" -e MAT_KHAU_UNG_DUNG="$(ngau_nhien)" -e MAT_KHAU_SAO_LUU="$(ngau_nhien)" -e POSTGRES_USER=postgres -e POSTGRES_DB=baseauth "$ten" sh /tmp/khoi-tao.sh
tu_choi "ten schema public bi tu choi" docker exec -e CAC_SCHEMA=public -e MAT_KHAU_MIGRATION="$(ngau_nhien)" -e MAT_KHAU_UNG_DUNG="$(ngau_nhien)" -e MAT_KHAU_SAO_LUU="$(ngau_nhien)" -e POSTGRES_USER=postgres -e POSTGRES_DB=baseauth "$ten" sh /tmp/khoi-tao.sh

if [ "$sai" -ne 0 ]; then echo "kiem-tra-vai-tro: $sai khang dinh SAI" >&2; exit 1; fi
echo "kiem-tra-vai-tro: tat ca khang dinh dat"

#!/usr/bin/env bash
# Tao bi mat ngau nhien cho compose (DT-TK-04, CSDL-26, BM-BI-02) trong deploy/secrets/. Khong ghi de tep da co tru khi --ghi-de.
# Mat khau >= 40 ky tu chu va so (an toan trong chuoi ket noi, khong can thoat ky tu). Thu muc nam ngoai git (.gitignore: secrets/).
#   - Moi bi mat ha tang la mot tep mot gia tri (mat-khau-*, khoa-*-s3): compose mount /run/secrets/<ten>, doc qua *_FILE.
#     Tep 0444 de uid khong root trong container (postgres 999, valkey 999) doc duoc; thu muc 0700 chan nguoi dung khac tren may chu.
#   - api.env, migration.env: chuoi ket noi .NET (host Api chua doc *_FILE; xem ghi chu dau compose.yaml), 0600.
# Dung: deploy/tao-secret.sh [--ghi-de]
set -euo pipefail
umask 077

thu_muc="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)/secrets"
ghi_de=0
[ "${1:-}" = "--ghi-de" ] && ghi_de=1
mkdir -p "$thu_muc"
chmod 700 "$thu_muc"

ngau_nhien() { head -c 96 /dev/urandom | base64 | tr -dc 'A-Za-z0-9' | head -c 40; }

if [ "$ghi_de" -eq 0 ] && [ -n "$(ls -A "$thu_muc")" ]; then
  echo "tao-secret: $thu_muc da co tep; dung --ghi-de de tao lai (doi mat khau role chi co hieu luc khi khoi tao lai CSDL)" >&2
  exit 1
fi
# --ghi-de: bo tep cu cua chinh deploy/secrets (duong dan tinh tu vi tri script, khong tu bien ngoai).
find "$thu_muc" -mindepth 1 -maxdepth 1 -type f -delete

ma_du_an=baseauth
mk_migration="$(ngau_nhien)"
mk_ung_dung="$(ngau_nhien)"
mk_sao_luu="$(ngau_nhien)"
mk_valkey="$(ngau_nhien)"

tep_mot_gia_tri() { # tep_mot_gia_tri <ten> <gia tri>: khong xuong dong cuoi (doc nguyen van qua *_FILE)
  printf '%s' "$2" > "$thu_muc/$1"
  chmod 444 "$thu_muc/$1"
}
tep_mot_gia_tri mat-khau-postgres "$(ngau_nhien)"
tep_mot_gia_tri mat-khau-migration "$mk_migration"
tep_mot_gia_tri mat-khau-ung-dung "$mk_ung_dung"
tep_mot_gia_tri mat-khau-sao-luu "$mk_sao_luu"
tep_mot_gia_tri mat-khau-valkey "$mk_valkey"
tep_mot_gia_tri khoa-truy-cap-s3 "$(ngau_nhien | head -c 20)"
tep_mot_gia_tri khoa-bi-mat-s3 "$(ngau_nhien)"

cat > "$thu_muc/api.env" <<EOF
ConnectionStrings__${ma_du_an}-db=Host=postgres;Port=5432;Database=${ma_du_an};Username=${ma_du_an}_ung_dung;Password=${mk_ung_dung}
ConnectionStrings__valkey=valkey:6379,password=${mk_valkey}
EOF
# Chuoi ket noi role migration cho EF migration bundle (CSDL-22): chay tu may trien khai, khong dua vao host Api.
cat > "$thu_muc/migration.env" <<EOF
ConnectionStrings__${ma_du_an}-db=Host=postgres;Port=5432;Database=${ma_du_an};Username=${ma_du_an}_migration;Password=${mk_migration}
EOF
echo "tao-secret: da tao $(find "$thu_muc" -mindepth 1 -maxdepth 1 -type f | wc -l) tep trong $thu_muc"

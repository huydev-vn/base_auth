#!/usr/bin/env bash
# Tao bi mat ngau nhien cho compose (DT-TK-04, CSDL-26): deploy/secrets/*.env. Khong ghi de tep da co tru khi --ghi-de.
# Mat khau >= 40 ky tu chu va so (an toan trong chuoi ket noi, khong can thoat ky tu). Tep nam ngoai git (.gitignore: secrets/).
# Dung: deploy/tao-secret.sh [--ghi-de]
set -euo pipefail
umask 077

thu_muc="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)/secrets"
ghi_de=0
[ "${1:-}" = "--ghi-de" ] && ghi_de=1
mkdir -p "$thu_muc"

ngau_nhien() { head -c 96 /dev/urandom | base64 | tr -dc 'A-Za-z0-9' | head -c 40; }

if [ "$ghi_de" -eq 0 ] && ls "$thu_muc"/*.env >/dev/null 2>&1; then
  echo "tao-secret: $thu_muc da co tep .env; dung --ghi-de de tao lai (doi mat khau role chi co hieu luc khi khoi tao lai CSDL)" >&2
  exit 1
fi

ma_du_an=baseauth
mk_migration="$(ngau_nhien)"
mk_ung_dung="$(ngau_nhien)"
mk_sao_luu="$(ngau_nhien)"
mk_valkey="$(ngau_nhien)"

cat > "$thu_muc/postgres.env" <<EOF
POSTGRES_PASSWORD=$(ngau_nhien)
MAT_KHAU_MIGRATION=$mk_migration
MAT_KHAU_UNG_DUNG=$mk_ung_dung
MAT_KHAU_SAO_LUU=$mk_sao_luu
EOF
cat > "$thu_muc/api.env" <<EOF
ConnectionStrings__${ma_du_an}-db=Host=postgres;Port=5432;Database=${ma_du_an};Username=${ma_du_an}_ung_dung;Password=${mk_ung_dung}
ConnectionStrings__valkey=valkey:6379,password=${mk_valkey}
EOF
cat > "$thu_muc/valkey.env" <<EOF
MAT_KHAU_VALKEY=$mk_valkey
EOF
cat > "$thu_muc/kho-doi-tuong.env" <<EOF
AWS_ACCESS_KEY_ID=$(ngau_nhien | head -c 20)
AWS_SECRET_ACCESS_KEY=$(ngau_nhien)
EOF
# Chuoi ket noi role migration cho EF migration bundle (CSDL-22): chay tu may trien khai, khong dua vao host Api.
cat > "$thu_muc/migration.env" <<EOF
ConnectionStrings__${ma_du_an}-db=Host=postgres;Port=5432;Database=${ma_du_an};Username=${ma_du_an}_migration;Password=${mk_migration}
EOF
echo "tao-secret: da tao $(ls "$thu_muc"/*.env | wc -l) tep trong $thu_muc"

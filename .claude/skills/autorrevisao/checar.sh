#!/usr/bin/env bash
# uso: checar.sh [base]. sai com 1 se tiver FALHA
set -uo pipefail
export LC_ALL=C.UTF-8
cd "$(git rev-parse --show-toplevel)" || exit 1

base=${1:-origin/main}
range=$(git merge-base "$base" HEAD)..HEAD || exit 1
failures=0

ok() { echo "ok     $1"; }
fail() { echo "FALHA  $1"; failures=$((failures + 1)); }
look() { echo "OLHAR  $1"; }

# $1 = ok, $2 = nivel, $3 = msg, resto = o que achou
report() {
  if [[ -z "$4" ]]; then ok "$1"; else "$2" "$3"; echo "$4" | sed 's/^/         /'; fi
}

changed() { git diff --name-only --diff-filter=d "$range" -- "$@"; }

# so linha adicionada, com o arquivo na frente
added() {
  git diff -U0 --diff-filter=d "$range" -- "$@" |
    awk '/^\+\+\+ /{f=substr($0,7);next} /^\+/{print f": "substr($0,2)}'
}

echo "== $(git rev-parse --short HEAD) contra $base: $(git rev-list --count "$range") commits, $(changed | wc -l) arquivos"

report "nada fora de commit" fail "tem mudanca fora de commit" "$(git status --porcelain)"

bad_titles=$(git log --no-merges --format=%s "$range" | while IFS= read -r title; do
  if [[ ${#title} -gt 72 ]]; then echo "mais de 72: $title"; fi
  if ! [[ $title =~ ^(feat|fix|refactor|test|docs|ci|chore|perf|build)(\([a-z-]+\))?!?:\ .+ ]]; then echo "fora do padrao: $title"; fi
done)
report "mensagens de commit no padrao" fail "mensagem de commit" "$bad_titles"

report "registro de uso de IA atualizado" fail "docs/USO-DE-IA.md nao mudou" \
  "$([[ -n "$(changed docs/USO-DE-IA.md)" ]] || echo "registre as decisoes deste PR")"

report "nenhum segredo aparente" fail "parece segredo" \
  "$(added . ':!.claude/skills/autorrevisao/checar.sh' | grep -iE 'BEGIN [A-Z ]*PRIVATE KEY|gh[pousr]_[A-Za-z0-9]{30}|AKIA[0-9A-Z]{16}|(password|senha|secret|token|api_?key)["'"'"']?\s*[:=]\s*["'"'"'][^"'"'"'$<{]{6,}')"

report "dominio sem framework" fail "dominio usando framework" \
  "$(added 'src/Orders.Domain/*.cs' 'src/Orders.SharedKernel/*.cs' | grep -E 'using (Microsoft\.(EntityFrameworkCore|AspNetCore|Extensions)|Dapper|Npgsql|RabbitMQ|Orders\.(Application|Infrastructure|Api))')"

report "dominio sem set publico" fail "set publico no dominio" \
  "$(added 'src/Orders.Domain/*.cs' 'src/Orders.SharedKernel/*.cs' | grep -E 'public .*\{ *get; *set; *\}')"

report "comentarios curtos" fail "comentario com mais de 3 linhas" \
  "$(changed '*.cs' | while IFS= read -r f; do
    awk -v f="$f" '/^[ \t]*\/\//{n++; if(n==4) print f":"NR-3; next} {n=0}' "$f"
  done)"

report "nomes sem data, info, helper, manager, utils" look "nome vago" \
  "$(added '*.cs' | grep -E '\b(class|record|interface|struct) \w*(Helper|Manager|Utils?|Info|Data)\b|\b(var|string|int|object) (data|info|temp|tmp|obj)\b')"

report "sem TODO nem codigo comentado" look "sobra no codigo" \
  "$(added '*.cs' | grep -E '\b(TODO|FIXME|HACK)\b|: *//.*;\s*$')"

report "codigo novo veio com teste" look "src mudou e tests nao" \
  "$([[ -n "$(changed 'src/*.cs')" && -z "$(changed 'tests/*.cs')" ]] && changed 'src/*.cs')"

log=$(mktemp)
trap 'rm -f "$log"' EXIT
for step in "dotnet format --verify-no-changes" "dotnet test"; do
  if $step >"$log" 2>&1; then ok "$step"; else fail "$step"; tail -20 "$log" | sed 's/^/         /'; fi
done
grep -E '^\s*total:' "$log" | sed 's/^ */       testes, /'

echo "== $failures falha(s)"
[[ "$failures" -eq 0 ]]

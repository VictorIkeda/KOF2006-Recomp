#!/usr/bin/env bash
# Prepara o tradutor (eerecomp e vurecomp) com as ferramentas de tools/portable e as bibliotecas de third_party.
# Nada e baixado: se faltar algo, este script para e diz o que falta.
# Prepares the translator with the tools in tools/portable and the libraries in third_party. Nothing is downloaded.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
case "$ROOT" in *"'"*) case "$(uname -s)" in MINGW*|MSYS*) ROOT=$(cd "$ROOT" && pwd -W) ;; esac ;; esac

for need in third_party/wgpu-native/lib/libwgpu_native.a third_party/sdl2/lib/libSDL2.dll.a third_party/dxc/dxcompiler.dll third_party/dxc/dxil.dll; do
  [ -f "$ROOT/$need" ] || { echo "falta $need: extraia o pacote inteiro de novo / missing: extract the whole package again" >&2; exit 1; }
done
for tool in cmake ninja python; do
  command -v "$tool" > /dev/null || { echo "falta $tool em tools/portable / $tool is missing from tools/portable" >&2; exit 1; }
done

cxx_tools=1
cxx_reprobe=1
. "$ROOT/scripts/cxx.sh"
unset cxx_reprobe
. "$ROOT/scripts/configure.sh"
check_configuration "$ROOT/build/tools" CMAKE_BUILD_TYPE
configure_folder "$ROOT/build/tools" CMAKE_BUILD_TYPE -DCMAKE_BUILD_TYPE=Release -DPS2_REQUIRE_SDL2=ON "${cxx_flags[@]}" || exit 1
ninja -C "$ROOT/build/tools" eerecomp vurecomp
echo "== ready"

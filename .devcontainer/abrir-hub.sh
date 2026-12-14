#!/bin/bash
# Abre o Unity Hub na tela do noVNC (porta 6080) sem GPU, e mostra o log.
pkill -f unityhub 2>/dev/null; sleep 2
command -v unityhub >/dev/null || bash "$(dirname "$0")/instalar-unity-hub.sh"
export DISPLAY=:1
export ELECTRON_DISABLE_GPU=1
export LIBGL_ALWAYS_SOFTWARE=1
nohup unityhub --no-sandbox --disable-gpu --disable-gpu-compositing --in-process-gpu --disable-dev-shm-usage > /tmp/unityhub.log 2>&1 &
echo "Abrindo o Unity Hub... espere 30 segundos."
sleep 30
echo "----- log do Unity Hub -----"
tail -n 25 /tmp/unityhub.log
echo "----- fim. Agora abra a aba do noVNC (porta 6080). -----"

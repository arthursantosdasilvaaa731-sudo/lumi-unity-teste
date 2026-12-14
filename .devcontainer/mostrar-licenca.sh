#!/bin/bash
# Mostra a licença gerada pelo Unity Hub para copiar no segredo UNITY_LICENSE
F=~/.local/share/unity3d/Unity/Unity_lic.ulf
if [ -f "$F" ]; then cat "$F"; else echo "Licença ainda não criada. No Unity Hub: Preferences > Licenses > Add > Get a free personal license"; fi

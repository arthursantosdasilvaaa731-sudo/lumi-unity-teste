#!/bin/bash
# Instala o Unity Hub (gratuito) dentro do Codespace
set -e
wget -qO - https://hub.unity3d.com/linux/keys/public | gpg --dearmor | sudo tee /usr/share/keyrings/Unity_Technologies_ApS.gpg > /dev/null
echo "deb [signed-by=/usr/share/keyrings/Unity_Technologies_ApS.gpg] https://hub.unity3d.com/linux/repos/deb stable main" | sudo tee /etc/apt/sources.list.d/unityhub.list
sudo apt-get update && sudo apt-get install -y unityhub
mkdir -p ~/Desktop
printf '[Desktop Entry]\nName=Unity Hub\nExec=unityhub --no-sandbox\nType=Application\n' > ~/Desktop/unityhub.desktop
chmod +x ~/Desktop/unityhub.desktop
echo "Unity Hub instalado."

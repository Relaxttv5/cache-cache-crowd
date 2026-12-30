# Cache Cache Crowd

Jeu multijoueur **type "Ou est Charlie"** pour [s&box](https://sbox.game) (max 8 joueurs).

## Concept

- **Phase cacheur** : les cacheurs choisissent un deguisement et se fondent dans une foule de PNJ IA.
- **Phase chercheur** : un joueur en **vue de dessus** (camera orthographique sur un monde 3D) clique pour denoncer les suspects.
- **Rotation des roles** chaque manche, premier joueur a X manches gagnees.

## Structure

```
code/
  GameMode.cs          # Composant principal du mode de jeu
  RoundManager.cs      # Machine a etats des manches / score
  PlayerController.cs  # Roles (chercheur/cacheur), camera, etat attrape
  CrowdAI.cs           # PNJ IA de la foule
  CrowdSpawner.cs      # Points d'apparition
cache-cache-crowd.addon
```

## Installer / faire tourner

1. Installe **s&box** depuis [Steam](https://store.steampowered.com/app/590830/sbox/).
2. Clone ce depot dans `sbox/addons/` :

   ```bash
   git clone https://github.com/Relaxttv5/cache-cache-crowd.git cache-cache-crowd
   ```

3. Ouvre **sbox Editor**, charge le projet, puis **Play**.

## TODO / prochaines etapes

- [ ] Integrer de vrais assets (personnages, vetements, 3 maps sur 3 themes).
- [ ] Camerara orthographique + picking du chercheur (clic pour denoncer).
- [ ] Synchronisation reseau complete (Networking / RPC).
- [ ] UI (HUD : nombre de cacheurs restants, chrono, scores).
- [ ] Rotation de 3 maps (plage, fete foraine, marche de Noel).

## Non-technique : ce que je (l'IA) peux et ne peux pas faire

- **Oui** : generer tout le code C#, creer/maintenir ce depot GitHub.
- **Non** : piloter l'editeur s&box a distance (pas de connexion directe a la scene 3D).
  Tu restes maitre des clics dans l'editeur ; moi je te fournis le code et la structure.

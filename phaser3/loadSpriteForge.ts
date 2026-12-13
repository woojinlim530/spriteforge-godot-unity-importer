export function preloadSpriteForgeAtlas(scene: any, key: string, pngUrl: string, jsonUrl: string) {
  scene.load.atlas(key, pngUrl, jsonUrl);
}

export function registerSpriteForgeAnims(
  scene: any,
  key: string,
  rows = 4,
  cols = 4,
  frameRate = 8,
  rowNames = ["walk_down", "walk_left", "walk_right", "walk_up"]
) {
  for (let r = 0; r < rows; r++) {
    const animKey = `${key}_${rowNames[r] || `row_${r}`}`;
    if (scene.anims.exists(animKey)) continue;
    const frames = [];
    for (let c = 0; c < cols; c++) {
      frames.push({ key, frame: `frame_r${r}_c${c}.png` });
    }
    scene.anims.create({ key: animKey, frames, frameRate, repeat: -1 });
  }
}

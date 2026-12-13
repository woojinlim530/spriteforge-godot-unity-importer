extends Node
class_name SpriteForgeLoader

## Builds a Godot 4 SpriteFrames resource from any uniform foot-aligned spritesheet.png
static func build_sprite_frames(
	sheet: Texture2D,
	cols: int = 4,
	rows: int = 4,
	fps: float = 8.0,
	row_names: PackedStringArray = PackedStringArray(["walk_down", "walk_left", "walk_right", "walk_up"])
) -> SpriteFrames:
	var sf := SpriteFrames.new()
	if sf.has_animation("default"):
		sf.remove_animation("default")

	var cell_w := int(sheet.get_width() / cols)
	var cell_h := int(sheet.get_height() / rows)

	for r in range(rows):
		var anim_name := row_names[r] if r < row_names.size() else "anim_%d" % r
		sf.add_animation(anim_name)
		sf.set_animation_speed(anim_name, fps)
		sf.set_animation_loop(anim_name, true)
		for c in range(cols):
			var atlas := AtlasTexture.new()
			atlas.atlas = sheet
			atlas.region = Rect2(c * cell_w, r * cell_h, cell_w, cell_h)
			sf.add_frame(anim_name, atlas)

	return sf

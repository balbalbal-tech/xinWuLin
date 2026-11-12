extends SceneTree

func fail(message: String) -> void:
	push_error(message)
	quit(1)

func _initialize() -> void:
	var args := OS.get_cmdline_user_args()
	if args.size() != 2:
		fail("expected inputs/report")
		return
	var manifest = JSON.parse_string(FileAccess.get_file_as_string(args[0]))
	if typeof(manifest) != TYPE_DICTIONARY or manifest.contents.size() != 111 or int(manifest.target_count) != 112:
		fail("input cardinality")
		return
	var rows: Array = []
	var targets := 0
	for item in manifest.contents:
		var buffer := FileAccess.get_file_as_bytes(item.path)
		if buffer.size() != int(item.bytes):
			fail("raw byte count")
			return
		var hash := HashingContext.new()
		if hash.start(HashingContext.HASH_SHA256) != OK or hash.update(buffer) != OK or hash.finish().hex_encode() != item.sha256:
			fail("raw SHA256")
			return
		hash = null
		var image := Image.new()
		var error := image.load_png_from_buffer(buffer)
		buffer = PackedByteArray()
		if error != OK or image.is_empty() or image.get_width() != int(item.width) or image.get_height() != int(item.height):
			image = null
			fail("decode or dimensions")
			return
		rows.append({"sha256": item.sha256, "width": image.get_width(), "height": image.get_height(), "targets": item.targets, "error": error})
		targets += item.targets.size()
		image = null
		print("PNG " + item.sha256)
	if rows.size() != 111 or targets != 112:
		fail("result cardinality")
		return
	var text := JSON.stringify({"scope": "FRESH_MAP170_PNG111_DECODE_ONLY", "rows": rows, "target_count": targets})
	if text.to_utf8_buffer().size() > 262144:
		fail("report cap")
		return
	var file := FileAccess.open(args[1], FileAccess.WRITE)
	if file == null:
		fail("report open")
		return
	file.store_string(text)
	var error := file.get_error()
	file.close()
	if error != OK:
		fail("report write")
		return
	print("PASS FRESH MAP170 PNG111 TARGETS112")
	quit(0)

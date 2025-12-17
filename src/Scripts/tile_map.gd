extends TileMapLayer

func _ready() -> void:
	var filled_tiles := get_used_cells()
	for filled_tile: Vector2i in filled_tiles:
		var neighboring_tiles := get_surrounding_cells(filled_tile)
		for neighbor: Vector2i in neighboring_tiles: # Iterate through neighboring tiles
				if (get_cell_source_id(neighbor) == -1): # Check if the neighboring tile is empty
					set_cell(neighbor, 0, Vector2i(0, 1)) # Replace with the empty tile that has a collision shape

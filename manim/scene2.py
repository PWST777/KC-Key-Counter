from manim import *

class Section2(Scene):
    def construct(self):

        # Background pattern

        background = NumberPlane(
            x_range = [-10, 10, 0.8],
            y_range = [-6, 6, 0.8],

            background_line_style = {
                "stroke_color": GREY,
                "stroke_width": 1,
                "stroke_opacity": 0.25
            },

            axis_config = {
                "stroke_opacity": 0
            }
        )

        self.play(Create(background), run_time = 1)

        # NVS title + text

        nvs_text = Text("Non-Volatile Storage", font_size = 35)
        nvs_text.shift([-4.4, 3.45, 0])

        self.play(Write(nvs_text), run_time = 1)

        nvs_title = Text("NVS", font_size = 120, color = BLUE)
        nvs_title.shift([-5, 2.45, 0])

        self.play(Write(nvs_title), run_time = 1)

        # Memory grid

        gridSize = 10
        cellSize = 0.7

        edge_coef = (((gridSize - 1) / 2) * cellSize)

        grid = VGroup()

        for r in range(gridSize):
            for c in range(gridSize):
                cell = Square(side_length = cellSize, stroke_width = 5)

                cell.move_to([
                    -edge_coef + (cellSize * c),
                    edge_coef - (cellSize * r), 0
                ])

                grid.add(cell)
        grid.shift([3, 0, 0])
        
        self.play(Create(grid), run_time = 1)

        # 20kb text

        kb_text = Text("20kb", font_size = 200, stroke_width = 5, color = BLACK)
        kb_text.shift([3, 0, 0])

        self.play(Write(kb_text), run_time = 1)

        # 20kb text + NVS title & text are faded out

        self.play(FadeOut(kb_text), FadeOut(nvs_title), FadeOut(nvs_text), run_time = 1)

        # Save packet + text

        save_packet = Square(side_length = 5, stroke_width = 5, stroke_color = WHITE)
        save_packet.shift([-4, 0, 0])

        sp_text = Text("Save Packet", font_size = 50)
        sp_text.shift([-4, 3, 0])

        self.play(LaggedStart(Create(save_packet), Write(sp_text), lag_ratio = 0.2), run_time = 1.1)


        save_section1 = Square(side_length = 2.5, stroke_width = 5, color = GREEN, fill_opacity = 0.5)
        save_section1.shift([-5.25, 1.25, 0])

        section1_text = Text("Keys", font_size = 55, stroke_width = 3)
        section1_text.shift([-5.25, 1.6, 0])

        section1_type = Text("uint32", font = "Consolas", font_size = 40, stroke_width = 3)
        section1_type.shift([-5.25, 0.8, 0])


        save_section2 = Square(side_length = 2.5, stroke_width = 5, color = YELLOW, fill_opacity = 0.5)
        save_section2.shift([-2.75, 1.25, 0])

        section2_text = Text("Clicks", font_size = 55, stroke_width = 3)
        section2_text.shift([-2.75, 1.7, 0])

        section2_type = Text("uint32", font = "Consolas", font_size = 40, stroke_width = 3)
        section2_type.shift([-2.75, 0.8, 0])


        save_section3 = Square(side_length = 2.5, stroke_width = 5, color = PURPLE, fill_opacity = 0.5)
        save_section3.shift([-5.25, -1.25, 0])

        section3_text = Text("Time", font_size = 55, stroke_width = 3)
        section3_text.shift([-5.25, -0.8, 0])

        section3_type = Text("uint32", font = "Consolas", font_size = 40, stroke_width = 3)
        section3_type.shift([-5.25, -1.7, 0])


        save_section4 = Polygon(
            [1.25, 1.25, 0],
            [-1.25, 1.25, 0],
            [-1.25, -1.25, 0],
            [0, -1.25, 0],
            [0, 0, 0],
            [1.25, 0, 0],
            stroke_width = 5, 
            color = ORANGE,
            fill_opacity = 0.5
        )
        save_section4.shift([-2.75, -1.25, 0])

        section4_text = Text("Index", font_size = 55, stroke_width = 3)
        section4_text.shift([-2.75, -0.8, 0])

        section4_type = Text("uint24", font = "Consolas", font_size = 40, stroke_width = 3)
        section4_type.shift([-2.75, -1.7, 0])

        self.play(
            LaggedStart(
                LaggedStart(
                    Create(save_section1), 
                    Write(section1_text), 
                    Write(section1_type), 
                lag_ratio = 0.1),
                LaggedStart(
                    Create(save_section2), 
                    Write(section2_text), 
                    Write(section2_type), 
                lag_ratio = 0.1),
            lag_ratio = 0.3),
        run_time = 1.4)

        self.play(
            LaggedStart(
                Create(save_section3), 
                Write(section3_text), 
                Write(section3_type), 
            lag_ratio = 0.1),
        run_time = 1.1)
        
        self.play(
            LaggedStart(
                Create(save_section4), 
                Write(section4_text), 
                Write(section4_type), 
            lag_ratio = 0.1),
        run_time = 1.1)

        sTotal_text = Text("15 bytes", font_size = 50)
        sTotal_text.shift([-4, -3, 0])

        self.play(Write(sTotal_text), run_time = 0.9)

        # Move generated cell to the 1st cell in the grid

        obj_cell = VGroup()
        obj_cell.add(save_packet, save_section1, save_section2, save_section3, save_section4)

        # Separate VGroup for the labels as they will fade out

        obj_texts = VGroup()
        obj_texts.add(section1_text, section1_type,
        section2_text, section2_type,
        section3_text, section3_type,
        section4_text, section4_type)

        self.play(FadeOut(obj_texts, sTotal_text, sp_text), run_time = 0.5)

        self.play(
            obj_cell.animate.scale(cellSize / 5).move_to([
                -edge_coef + 3,
                edge_coef, 0
            ]),
        run_time = 0.7)

        # Center the memory grid and the memory packet on screen

        self.play(
            obj_cell.animate.move_to([
                -edge_coef,
                edge_coef, 0
            ]),
            grid.animate.move_to([0, 0, 0]),
        run_time = 0.7)

        # 0.075% of 20kb text

        percent_text = Text("0.075%", font_size = 60)
        percent_text.shift([-edge_coef - 2, edge_coef, 0])

        ofTotal_text = Text("of 20kb", font_size = 35)
        ofTotal_text.shift([-edge_coef - 1.5, edge_coef - 0.6, 0])

        self.play(
            LaggedStart(
                Write(percent_text),
                Write(ofTotal_text),
            lag_ratio = 0.3), 
        run_time = 1.3)

        self.play(FadeOut(percent_text, ofTotal_text), run_time = 0.5)

        # Focus & unfocus on 1 cell + 10k lifetime cycles text

        self.play(
            FadeOut(grid),
            obj_cell.animate.scale(7 / cellSize).move_to([0, 0, 0]),
        run_time = 0.7)

        lifetime_text = Text("10,000 lifetime cycles", font_size = 75, stroke_width = 4, color = GREY)
        self.play(Write(lifetime_text), run_time = 1.5)
        self.play(FadeOut(lifetime_text), run_time = 0.5)

        self.play(
            FadeIn(grid),
            obj_cell.animate.scale(cellSize / 7).move_to([
                -edge_coef,
                edge_coef, 0
            ]),
        run_time = 0.7)

        # Move grid further to the left & show the slot system text

        self.play(
            obj_cell.animate.move_to([
                -edge_coef - 3,
                edge_coef, 0
            ]),
            grid.animate.move_to([-3, 0, 0]),
        run_time = 0.7)

        slotSys_text = Text("Slot\nSystem", font_size = 100, color = BLUE)
        slotSys_text.shift([3, 0, 0])

        self.play(Write(slotSys_text), run_time = 1)
        self.play(FadeOut(slotSys_text), run_time = 0.65)

        # Scale horizontally & recenter the grid

        scaleCoef = 1.35

        self.play(
            grid.animate.scale([scaleCoef, 1, 1]).move_to([0, 0, 0]),
            obj_cell.animate.scale([scaleCoef, 1, 1]).move_to([
                -edge_coef * scaleCoef,
                edge_coef, 0
            ]),
        run_time = 0.7)

        self.play(FadeOut(obj_cell), run_time = 0.5)

        # Create a 10x10 grid of text objects

        text_grid = VGroup()

        for r in range(gridSize):
            for c in range(gridSize):
                txt = Text(f"{((r * gridSize) + c + 1)}", font = "Consolas", font_size = 40, stroke_width = 3)

                txt.move_to([
                    (-edge_coef + (cellSize * c)) * scaleCoef,
                    edge_coef - (cellSize * r), 0
                ])

                text_grid.add(txt)
        
        # Shine over all the cells & fade in their text objects

        self.play(
            LaggedStart(
                LaggedStart( # Write all the labels
                    *[
                        Write(txt)
                        for txt in text_grid
                    ],
                lag_ratio = 0.01),
                LaggedStart( # Shine over all the cells
                    *[
                        square.animate.set_fill(opacity = 0.6)
                        for square in grid
                    ],
                lag_ratio = 0.01),
            lag_ratio = 0.1),
        run_time = 1.2)

        self.play(
            LaggedStart(
                LaggedStart( # Remove all the shine from the cells
                    *[
                        square.animate.set_fill(opacity = 0)
                        for square in grid
                    ],
                lag_ratio = 0.01),
                LaggedStart( # Fade out all the labels
                    *[
                        FadeOut(txt)
                        for txt in text_grid
                    ],
                lag_ratio = 0.01),
            lag_ratio = 0.3),
        run_time = 1.2)

        
        # Rescale back to regular size & move grid to the right & refocus the memory cell

        self.play(FadeIn(obj_cell), run_time = 0.5)

        self.play(
            grid.animate.scale([1 / scaleCoef, 1, 1]).move_to([3, 0, 0]),
            obj_cell.animate.scale([1 / scaleCoef, 1, 1]).move_to([
                -edge_coef + 3,
                edge_coef, 0
            ]),
        run_time = 0.7)

        self.play(obj_cell.animate.scale(5 / cellSize).move_to([-4, 0, 0]), run_time = 0.7)

        # Fade out the indivitual sections and have 1 single color based on their 'index'

        self.play(save_section4.animate.scale(2).shift([-1.25, 1.25, 0]), run_time = 0.7)

        index_sq = Polygon(
            [1.25, 1.25, 0],
            [-1.25, 1.25, 0],
            [-1.25, -1.25, 0],
            [0, -1.25, 0],
            [1.25, -1.25, 0],
            [1.25, 0, 0],
            stroke_width = 5, 
            color = ManimColor.from_rgb([255, 190, 84]),
            stroke_color = WHITE,
            fill_opacity = 1
        )
        index_sq.shift([-4, 0, 0]).scale(2)

        self.play(Transform(save_section4, index_sq), run_time = 0.5)

        obj_cell.add(index_sq)

        index_text = Text("212", font = "Consolas", font_size = 180, stroke_width = 6,
            stroke_color = BLACK, color = BLACK, fill_opacity = 0.85)
        index_text.shift([-4, 0, 0])

        self.play(Write(index_text), run_time = 1)

        obj_cell.add(index_text)

        # Move generated cell to the 1st cell in the grid & scale up again

        self.play(
            grid.animate.scale([scaleCoef, 1, 1]).move_to([0, 0, 0]),
            obj_cell.animate.scale([(cellSize / 5) * scaleCoef, cellSize / 5, cellSize / 5]).move_to([
                -edge_coef * scaleCoef,
                edge_coef, 0
            ]),
        run_time = 0.7)

        # Regenerate text grid content & grid color based on each cell's 'index'

        gridContent = gridSize * gridSize
        for i in range(gridContent):
            text_value = 212 + i
            if text_value > 255:
                text_value -= gridContent

            text_grid[i] = Text(f"{text_value}", color = BLACK, stroke_color = BLACK,
            fill_opacity = 0.85, stroke_width = 3, font = "Consolas", font_size = 32)

            text_grid[i].move_to([
                (-edge_coef + (cellSize * (i % gridSize))) * scaleCoef,
                edge_coef - (cellSize * (i // gridSize)), 0
            ])

            low_text_value = text_value - 100
            grid[i].color = ManimColor([
                int(min(low_text_value * 2.3, 255)),
                int(min(low_text_value * 1.75, 255)),
                int(min(low_text_value * 0.77, 255)),
            ])
            grid[i].stroke_color = WHITE

        self.play(FadeOut(index_text), run_time = 0.3)

        # Show all the cells & fade in their text objects

        self.play(
            LaggedStart(
                LaggedStart( # Write all the labels
                    *[
                        Write(txt)
                        for txt in text_grid
                    ],
                lag_ratio = 0.01),
                LaggedStart( # Shine over all the cells
                    *[
                        square.animate.set_fill(opacity = 1)
                        for square in grid
                    ],
                lag_ratio = 0.01),
            lag_ratio = 0.1),
        run_time = 1.2)

        # Create the select outline and move it across the biggest index objects
        # Multiple objects are created to simulate motion blur

        all_boxes = VGroup()

        for i in range(20):
            select_box = Rectangle(width = cellSize * scaleCoef, height = cellSize,
            stroke_color = PURE_BLUE, stroke_opacity = 0.25, fill_opacity = 0.02, stroke_width = 10)

            select_box.move_to([
                -edge_coef * scaleCoef,
                edge_coef, 0
            ])

            all_boxes.add(select_box)

        self.play(
            *[
                Create(box)
                for box in all_boxes
            ], 
        run_time = 0.6)

        move_path = VMobject()

        path_points = [
            [-edge_coef * scaleCoef, edge_coef, 0],
            [edge_coef * scaleCoef, edge_coef, 0],
            [edge_coef * scaleCoef, edge_coef - (cellSize * 1), 0],
            [-edge_coef * scaleCoef, edge_coef - (cellSize * 1), 0],
            [-edge_coef * scaleCoef, edge_coef - (cellSize * 2), 0],
            [edge_coef * scaleCoef, edge_coef - (cellSize * 2), 0],
            [edge_coef * scaleCoef, edge_coef - (cellSize * 3), 0],
            [-edge_coef * scaleCoef, edge_coef - (cellSize * 3), 0],
            [-edge_coef * scaleCoef, edge_coef - (cellSize * 4), 0],
            [(-edge_coef + (cellSize * 4)) * scaleCoef, edge_coef - (cellSize * 4), 0],
            [(-edge_coef + (cellSize * 3)) * scaleCoef, edge_coef - (cellSize * 4), 0]
        ]

        move_path.set_points_as_corners(path_points)

        self.play(
            LaggedStart(
                *[
                    MoveAlongPath(box, move_path)
                    for box in all_boxes
                ], 
            lag_ratio = 0.001),
        run_time = 2)

        # Fade out the select outline, grid and cell object partially & 1,000,000 lifetime cycles text

        self.play(
            *[
                FadeOut(box)
                for box in all_boxes
            ], 
            FadeOut(obj_cell),
        run_time = 0.5)

        self.play(
            grid.animate.set_opacity(0.4), 
            text_grid.animate.set_opacity(0.4),
        run_time = 0.5)

        lifetime_text_2 = Text("1,000,000 lifetime cycles", font_size = 75, stroke_width = 4, color = GREY)
        self.play(Write(lifetime_text_2), run_time = 1.5)
        self.play(
            FadeOut(lifetime_text_2),
            grid.animate.set_opacity(1), 
            text_grid.animate.set_opacity(1),
        run_time = 0.5)

        # Rescale back to regular size & move grid to the right & refocus the memory cell
        
        self.play(
            grid.animate.scale([1 / scaleCoef, 1, 1]).move_to([3, 0, 0]),
            *[
                text_grid[i].animate.scale(0.8).move_to([
                    (-edge_coef + (cellSize * (i % gridSize)) + 3),
                    edge_coef - (cellSize * (i // gridSize)), 0
                ])
                for i in range(gridContent)
            ],
        run_time = 0.7)

        # Reposition cell object to where cell 255 is on the grid & focus on it

        obj_cell.move_to([(-edge_coef + (cellSize * 3)) + 3, edge_coef - (cellSize * 4), 0])
        obj_cell.scale([1 / scaleCoef, 1, 1])
        obj_cell.color = ManimColor([255, 255, 119])
        obj_cell.stroke_color = WHITE

        index_text_2 = Text("255", font = "Consolas", font_size = 180, stroke_width = 6,
        stroke_color = BLACK, color = BLACK, fill_opacity = 0.85)
        
        index_text_2.scale(cellSize / 5).move_to([(-edge_coef + (cellSize * 3)) + 3, edge_coef - (cellSize * 4), 0])

        obj_cell.remove(index_text)
        obj_cell.add(index_text_2)

        self.play(FadeIn(obj_cell), run_time = 0.2)

        self.play(
            obj_cell.animate.scale(5 / cellSize).move_to([-4, 0, 0]),
        run_time = 1)

        # The amount of times saved text

        amount_text = Paragraph("The amount of", "times saved", font_size = 40, stroke_width = 2,
        stroke_color = BLACK, color = BLACK, fill_opacity = 0.85, alignment = "center")
        amount_text.shift([-4, -1.7, 0])

        self.play(Write(amount_text), run_time = 1)

        self.wait()

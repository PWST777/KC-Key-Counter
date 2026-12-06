from manim import *
from PIL import Image

class Section4(ThreeDScene):
    def construct(self):

        # At the moment, this takes a REALLLYYY long to render, probably due to me designing with my ass

        # Angle camera

        self.set_camera_orientation(phi = 0.9, theta = -1.57)

        # Background pattern

        background = NumberPlane(
            x_range = [-15, 15, 0.8],
            y_range = [-10, 10, 0.8],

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

        # 12864LCD Objects + sections

        lcd_pcb = Rectangle(            
            width = 10, height = 7,
            color = GREEN,
            stroke_width = 5,
            fill_opacity = 0.2)

        lcd_border = RoundedRectangle(
            width = 9.3, height = 6.3,
            color = BLACK,
            corner_radius = 0.1,
            stroke_width = 5,
            fill_opacity = 0.7)

        lcd_screen = RoundedRectangle(
            width = 9, height = 5.8,
            color = PURE_BLUE,
            corner_radius = 0.1,
            stroke_width = 5,
            fill_opacity = 0.9)

        self.play(LaggedStart(
                Create(lcd_pcb),
                Create(lcd_border),
                Create(lcd_screen),
            lag_ratio = 0.2), 
        run_time = 1)

        lcd_obj = VGroup()

        lcd_obj.add(lcd_pcb)
        lcd_obj.add(lcd_border)
        lcd_obj.add(lcd_screen)

        # 12864LCD Pixels (yes, all 8192 of them)

        lcd_pixels = VGroup()

        pixel_size_h = (8.5 / 128)
        pixel_size_v = (5.3 / 64)
        for r in range(64):
            for c in range(128):
                pixel = Rectangle( # *0.7 for the gap inbetween pixels
                    width = pixel_size_h * 0.7, height = pixel_size_v * 0.7,
                    color = ManimColor([90, 0, 255]), fill_opacity = 1, stroke_width = 1
                )

                pixel.move_to([
                    -(pixel_size_h * 63.5) + (pixel_size_h * c),
                    (pixel_size_v * 31.5) - (pixel_size_v * r), 0
                ])

                lcd_pixels.add(pixel)

        self.play(FadeIn(lcd_pixels), run_time = 0.25)

        # Prepare the sections used for getting the actual image printed on the LCD using a greyscale image for reference

        image = Image.open("ConceptFull.png").convert("RGB")

        lcd_packets = VGroup()

        for r in range(8):
            for c in range(16):
                packet = VGroup()

                packet_base = Rectangle(
                    width = pixel_size_h * 8, height = pixel_size_v * 8,
                    stroke_width = 5, color = WHITE
                )

                packet.add(packet_base)

                posOffset_x = c * 8
                posOffset_y = r * 8
                for r2 in range(8):
                    for c2 in range(8):
                        r_, g_, b_ = image.getpixel((posOffset_x + c2, posOffset_y + r2))

                        lit_pixel = (r_ < 128 and g_ < 128 and b_ < 128)
                        pixel = Rectangle( # *0.7 for the gap inbetween pixels
                            width = pixel_size_h, height = pixel_size_v,
                            color = WHITE, fill_opacity = 1 if lit_pixel else 0, stroke_width = 1
                        )

                        pixel.move_to([
                            -(pixel_size_h * 3.5) + (pixel_size_h * c2),
                            (pixel_size_v * 3.5) - (pixel_size_v * r2), 0
                        ])

                        packet.add(pixel)
                lcd_packets.add(packet)

        for i in range(128):
            lcd_packets[i].move_to([i % 8 - 3.5, 5, 0]).scale(1.5)

        # Animate each individual 8x8 packet of pixels going onto the grid

        self.play(
            LaggedStart(
                *[
                    Succession(
                        FadeIn(lcd_packets[i]),
                        lcd_packets[i].animate.scale(0.6667).move_to([
                            -(pixel_size_h * 60) + (pixel_size_h * 8 * (i % 16)),
                            (pixel_size_v * 28) - (pixel_size_v * 8 * (i // 16)), 0
                        ]),
                        lcd_packets[i][0].animate.scale(0.6667).move_to([
                            -(pixel_size_h * 60) + (pixel_size_h * 8 * (i % 16)),
                            (pixel_size_v * 28) - (pixel_size_v * 8 * (i // 16)), 0
                        ]).set_stroke(width = 0),
                    )
                    for i in range(128)
                ],
            lag_ratio = 0.1), 
        run_time = 7)

        self.play(
            FadeOut(lcd_obj),
            FadeOut(lcd_pixels),
            FadeOut(lcd_packets),
        run_time = 0.5)

        # Select a cell area, reposition all the packets from the main grid in it & fade it on the screen 

        cell_area = VGroup()

        section_select_x = 12
        section_select_y = 2
        section_select_w = 4
        section_select_h = 6

        x_offset = -3
        y_offset = 1
        section_zoom = 2.5

        for r in range(section_select_h):
            for c in range(section_select_w):
                s_index = (section_select_x + c) + ((section_select_y + r) * 16)

                lcd_packets[s_index].move_to([
                    -(pixel_size_h * ((section_select_w - 1) * 4) * section_zoom) + (pixel_size_h * c * 8 * section_zoom) + x_offset,
                    (pixel_size_v * ((section_select_h - 1) * 4) * section_zoom) - (pixel_size_v * r * 8 * section_zoom) + y_offset, 0
                ]).scale(section_zoom)

                cell_area.add(lcd_packets[s_index])

        self.play(Create(cell_area), run_time = 1)

        # Lift up the first packet from the selection & grey out all the other cells

        s_index2 = section_select_x + (section_select_y * 16)
        self.play(
            *[
                AnimationGroup(
                    cell_area[i][0].animate.set_stroke(width = 5),
                    cell_area[i].animate.shift([0, 0, 0.7])
                )
                if i == 0 else
                AnimationGroup(
                    *[
                        cel.animate.set_fill(opacity = cel.get_fill_opacity() * 0.35)
                        .set_stroke(opacity = 0.35)
                        for cel in cell_area[i]
                    ]
                )
                for i in range(len(cell_area))
            ],
        run_time = 0.5)

        # Make the first packet be bigger and compare it with the text byte data

        self.play(
            cell_area[0].animate.scale(4).move_to([x_offset, y_offset, 0])
            .set_stroke(width = 3), 
        run_time = 0.5)

        code_string = [
            "const uint8_t",
            "s08_2[8] = {",
            "  0b00000101,",
            "  0b00001101,",
            "  0b00011110,",
            "  0b00011110,",
            "  0b00111110,",
            "  0b00111110,",
            "  0b01111100,",
            "  0b01111100 }",
        ]
        
        code_text = Paragraph(
            *code_string,
            font = "Consolas", 
            font_size = 61)
        code_text.shift([3, y_offset + 0.82, 0])

        code_text[0].set_color(BLUE)
        code_text[1].set_color(WHITE)
        code_text[1][0:5].set_color(BLUE_B)
        code_text[1][5:9].set_color(GREY_A)
        code_text[1][6].set_color(GREEN_A)
        code_text[2:10].set_color(GREEN_A)

        self.play(Write(code_text), run_time = 1.2)

        # Focus only the characters that are 1 in binary

        self.play(
            *[
                char_mob.animate.set_style(
                    stroke_width = 8 if char_str == '1' else 0,
                    fill_opacity = 1 if char_str == '1' else 0.2,
                    stroke_color = WHITE if char_str == '1' else GREY)
                for line_mob, line_str in zip(code_text, code_string)
                for char_mob, char_str in zip(line_mob, "".join(line_str.split()))
            ],
        run_time = 0.5)

        self.play(FadeOut(cell_area), FadeOut(code_text), run_time = 0.5)

        # Replay the LCD animation, this time using ConceptOutline and ConceptDigit
        
        self.play(LaggedStart(
                Create(lcd_pcb),
                Create(lcd_border),
                Create(lcd_screen),
            lag_ratio = 0.2), 
        run_time = 0.8)

        self.play(FadeIn(lcd_pixels), run_time = 0.25)
         
        # This time, the algorithm excludes packets that are 100% white
        
        images = ["ConceptOutline.png", "ConceptDigit.png", "ConceptFill.png"]
        img_count = len(images)

        lcd_packets2 = []
        lcd_packets2_pos = []

        for i in range(img_count):
            image = Image.open(images[i]).convert("RGB")

            lcd_packets2.append(VGroup())
            lcd_packets2_pos.append([])
        
            for r in range(8):
                for c in range(16):
                    posOffset_x = c * 8
                    posOffset_y = r * 8

                    use_section = False
                    for r2 in range(8):
                        for c2 in range(8):
                            r_, g_, b_ = image.getpixel((posOffset_x + c2, posOffset_y + r2))

                            lit_pixel = (r_ < 128 and g_ < 128 and b_ < 128)
                            if lit_pixel: 
                                use_section = True
                                break
                    if not use_section: continue # Skip empty sections

                    packet = VGroup()

                    packet_base = Rectangle(
                        width = pixel_size_h * 8, height = pixel_size_v * 8,
                        stroke_width = 5, color = WHITE
                    )
        
                    packet.add(packet_base)

                    for r2 in range(8):
                        for c2 in range(8):
                            r_, g_, b_ = image.getpixel((posOffset_x + c2, posOffset_y + r2))

                            lit_pixel = (r_ < 128 and g_ < 128 and b_ < 128)
                            pixel = Rectangle( # *0.7 for the gap inbetween pixels
                                width = pixel_size_h, height = pixel_size_v,
                                color = WHITE, fill_opacity = 1 if lit_pixel else 0, stroke_width = 1
                            )

                            pixel.move_to([
                                -(pixel_size_h * 3.5) + (pixel_size_h * c2),
                                (pixel_size_v * 3.5) - (pixel_size_v * r2), 0
                            ])

                            packet.add(pixel)
                    lcd_packets2[i].add(packet)
                    lcd_packets2_pos[i].append([c, r])

            for j in range(len(lcd_packets2[i])):
                lcd_packets2[i][j].move_to([j % 8 - 3.5, 5, 0]).scale(1.5)

        # For each 'layer', take all the pixels sections and place them in their respective positions

        for i in range(img_count):
            time_coef = (2 + len(lcd_packets2[i])) * 0.0555
            self.play(
                LaggedStart(
                    *[
                        Succession(
                            FadeIn(lcd_packets2[i][j]),
                            lcd_packets2[i][j].animate.scale(0.6667).move_to([
                                -(pixel_size_h * 60) + (pixel_size_h * 8 * lcd_packets2_pos[i][j][0]),
                                (pixel_size_v * 28) - (pixel_size_v * 8 * lcd_packets2_pos[i][j][1]), 0
                            ]),
                            lcd_packets2[i][j][0].animate.scale(0.6667).move_to([
                                -(pixel_size_h * 60) + (pixel_size_h * 8 * lcd_packets2_pos[i][j][0]),
                                (pixel_size_v * 28) - (pixel_size_v * 8 * lcd_packets2_pos[i][j][1]), 0
                            ]).set_stroke(width = 0),
                        )
                        for j in range(len(lcd_packets2[i]))
                    ],
                lag_ratio = 0.1), 
            run_time = time_coef)

        # Add for each individual layer an outline & text as the last element for the next animation

        for i in range(img_count):
            layerText = Text(f"Layer {(i + 1)}", font_size = 40)

            layerOutline = Rectangle(
                width = pixel_size_h * 128, height = pixel_size_v * 64,
                stroke_width = 5, stroke_color = WHITE, fill_opacity = 0.2) 
            layerText.next_to(layerOutline, RIGHT)

            lcd_packets2[i].add(layerText)
            lcd_packets2[i].add(layerOutline)

        # Separate the individual layers from the screen on the z-axis & merge back together

        self.play(
            *[
                Succession(
                    AnimationGroup(
                        Create(lcd_packets2[i][len(lcd_packets2[i]) - 1]),
                        Create(lcd_packets2[i][len(lcd_packets2[i]) - 2])
                    ),
                    lcd_packets2[i].animate.shift([0, 0, i * (2.5 / (img_count - 1)) + 0.5])
                )
                for i in range(img_count)
            ],
        run_time = 0.8)

        self.wait(0.2)

        self.play(
            *[
                Succession(
                    lcd_packets2[i].animate.shift([0, 0, -(i * (2.5 / (img_count - 1)) + 0.5)]),
                    AnimationGroup(
                        Uncreate(lcd_packets2[i][len(lcd_packets2[i]) - 1]),
                        Uncreate(lcd_packets2[i][len(lcd_packets2[i]) - 2])
                    )
                )
                for i in range(img_count)
            ],
        run_time = 0.8)

        # Fade out the last layer (ConceptFill) & redo it pixel by pixel

        self.play(FadeOut(lcd_packets2[2]), run_time = 0.5)

        # Regenerate every pixel that needs to be printed as a unique object

        l3_pixels = VGroup()

        move_path = VMobject()
        move_points = []

        image_2 = Image.open("ConceptFill.png").convert("RGB")

        for c in range(80): # Only render the first 80 pixels in length
            for r in range(64):
                r_, g_, b_ = image_2.getpixel((c, r))
                
                lit_pixel = (r_ < 128 and g_ < 128 and b_ < 128)
                if not lit_pixel: continue

                pixel = Rectangle(width = pixel_size_h, height = pixel_size_v, fill_opacity = 1)

                position = [
                    -(pixel_size_h * 63.5) + (pixel_size_h * c),
                    (pixel_size_v * 31.5) - (pixel_size_v * r), 0
                ]
                
                pixel.move_to(position)

                l3_pixels.add(pixel)
                move_points.append(position)

        move_path.set_points_as_corners(move_points)

        draw_cursor = Rectangle(width = pixel_size_h * 7, height = pixel_size_v * 7, 
        fill_opacity = 1, fill_color = RED, stroke_width = 0)

        draw_cursor.move_to(move_points[0])
        self.play(Create(draw_cursor), run_time = 0.5)

        runTime = 3

        self.play(
            Succession(
                *[
                    Create(px)
                    for px in l3_pixels
                ],
            ),
            MoveAlongPath(draw_cursor, move_path, rate_func = linear),
            run_time = runTime
        )

        self.wait()

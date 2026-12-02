from manim import *
from PIL import Image

class Section3(ThreeDScene):
    def construct(self):

        # At the moment, this takes a REALLLYYY long to render, probably due to me designing with my ass

        # Angle camera

        self.set_camera_orientation(phi = 0.9, theta = -1.57)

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
                        cel.animate.set_fill(opacity = cel.get_fill_opacity() * 0.5)
                        for cel in cell_area[i]
                    ]
                )
                for i in range(len(cell_area))
            ],
        run_time = 0.5)

        self.wait()

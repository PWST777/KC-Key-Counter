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
        
        # ESP32-S3 shape + Processor + Details

        esp32_width = 3.5
        esp32_height = 6.9

        esp32_base = RoundedRectangle(
            width = esp32_width, height = esp32_height,
            corner_radius = 0.2,
            stroke_width = 8,
            fill_opacity = 0.2
        )

        esp32_pinHoles = VGroup()

        hole_radius = 0.14
        holesPerColumn = 18

        for c in range(2):
            for r in range(holesPerColumn):
                hole = Circle(radius = hole_radius, stroke_width = 8, color = YELLOW)

                hole.move_to([
                    (-(esp32_width - 0.35 - hole_radius) / 2) + (esp32_width - 0.35 - hole_radius) * c,
                    ((esp32_height - 0.35 - hole_radius) / 2) - ((esp32_height - 0.35 - hole_radius) / (holesPerColumn - 1) * r), 0
                ])

                esp32_pinHoles.add(hole)

        esp32_processor = Square(
            side_length = esp32_width - 1.2,
            color = GREY,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        esp32_processor.shift([0, 2, 0])
        
        esp32_usbPort1 = Rectangle(
            width = 0.9, height = 0.7,
            color = GREY,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        esp32_usbPort1.shift([-0.6, -3.1, 0])

        esp32_usbPort2 = Rectangle(
            width = 0.9, height = 0.7,
            color = GREY,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        esp32_usbPort2.shift([0.6, -3.1, 0])

        self.play(
            LaggedStart(
                Create(esp32_base),
                Create(esp32_processor),
                Create(esp32_usbPort1),
                Create(esp32_usbPort2),
                Create(esp32_pinHoles),
            lag_ratio = 0.2),
        run_time = 1.5)

        # Lines pointing to the 2 USB ports (each line is the white line + grey shadow)

        l1_points = [
            [-0.6, -2.5, 0],
            [-0.6, -1.8, 0],
            [-5, -1.8, 0],
            [-5, -1, 0]
        ]

        l1_shadow = VMobject(color = GREY_D, stroke_width = 8)
        l1_line = VMobject(color = WHITE, stroke_width = 8)
        l1_line.set_points_as_corners(l1_points)
        l1_shadow.set_points_as_corners(l1_points)
        l1_shadow.shift([0.05, -0.05, 0])

        l2_points = [
            [0.6, -2.5, 0],
            [0.6, -1.8, 0],
            [5, -1.8, 0],
            [5, -1, 0]
        ]

        l2_shadow = VMobject(color = GREY_D, stroke_width = 8)
        l2_line = VMobject(color = WHITE, stroke_width = 8)
        l2_line.set_points_as_corners(l2_points)
        l2_shadow.set_points_as_corners(l2_points)
        l2_shadow.shift([0.05, -0.05, 0])

        self.play(
            Create(l1_shadow), Create(l1_line),
            Create(l2_shadow), Create(l2_line),
        run_time = 0.8)

        # USB1 and USB2 text + title

        usb1_text = Text("USB-C 1", font_size = 50)
        usb1_text.shift([-5, -0.5, 0])

        usb2_text = Text("USB-C 2", font_size = 50)
        usb2_text.shift([5, -0.5, 0])

        self.play(Write(usb1_text), Write(usb2_text), run_time = 0.6)


        usb1_title = Text("USB", font_size = 100, color = BLUE)
        usb1_title.shift([-5, 0.5, 0])
        
        usb2_title = Text("COM", font_size = 100, color = BLUE)
        usb2_title.shift([5, 0.5, 0])
    
        self.play(Write(usb1_title), Write(usb2_title), run_time = 0.75)


        usb1_desc = Paragraph("Can be used", "as USB", alignment = "center", font_size = 30, color = GREY)
        usb1_desc.shift([-5, 1.55, 0])
                
        usb2_desc = Paragraph("Used to power", "the board", alignment = "center", font_size = 30, color = GREY)
        usb2_desc.shift([5, 1.55, 0])
            
        self.play(Write(usb1_desc), Write(usb2_desc), run_time = 0.75)

        self.wait()

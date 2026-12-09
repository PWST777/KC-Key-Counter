from manim import *

class Section3(Scene):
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

        esp32 = VGroup()

        esp32_width = 2.8
        esp32_height = 5

        esp32_base = RoundedRectangle(
            width = esp32_width, height = esp32_height,
            corner_radius = 0.2,
            stroke_width = 8,
            fill_opacity = 0.2
        )
        esp32.add(esp32_base)

        esp32_pinHoles = VGroup()

        hole_radius = 0.14
        holesPerColumn = 12

        for c in range(2):
            for r in range(holesPerColumn):
                hole = Circle(radius = hole_radius, stroke_width = 8, color = YELLOW)

                hole.move_to([
                    (-(esp32_width - 0.35 - hole_radius) / 2) + (esp32_width - 0.35 - hole_radius) * c,
                    ((esp32_height - 0.35 - hole_radius) / 2) - ((esp32_height - 0.35 - hole_radius) / (holesPerColumn - 1) * r), 0
                ])

                esp32_pinHoles.add(hole)
        esp32.add(esp32_pinHoles)

        esp32_processor = Square(
            side_length = esp32_width - 1.2,
            color = GREY,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        esp32_processor.shift([0, 1.55, 0])
        esp32.add(esp32_processor)
        
        esp32_usbPort1 = Rectangle(
            width = 0.7, height = 0.55,
            color = GREY,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        esp32_usbPort1.shift([-0.52, -2.225, 0])
        esp32.add(esp32_usbPort1)

        esp32_usbPort2 = Rectangle(
            width = 0.7, height = 0.55,
            color = GREY,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        esp32_usbPort2.shift([0.52, -2.225, 0])
        esp32.add(esp32_usbPort2)

        esp32.rotate([0, 0, 1.5707]).shift([-4.18, 0, 0])

        self.play(
            LaggedStart(
                Create(esp32_base),
                Create(esp32_processor),
                Create(esp32_usbPort1),
                Create(esp32_usbPort2),
                Create(esp32_pinHoles),
            lag_ratio = 0.2),
        run_time = 1.2)

        # Mouse & Keyboard ESP devices text

        dev1_text = Text("ESP #1", font_size = 50, color = ORANGE)
        dev1_desc = Text("Mouse", font_size = 30, color = GREY)

        dev1_text.shift([-5.53, 3.1, 0])
        dev1_desc.shift([-6, 3.6, 0])

        dev2_text = Text("ESP #2", font_size = 50, color = YELLOW)
        dev2_desc = Text("Keyboard", font_size = 30, color = GREY)

        dev2_text.shift([-5.53, -3.1, 0])
        dev2_desc.shift([-5.78, -3.6, 0])

        self.play(
            LaggedStart(
                AnimationGroup(
                    Write(dev1_text),
                    Write(dev2_text)
                ),
                AnimationGroup(
                    Write(dev1_desc),
                    Write(dev2_desc)
                ),
            lag_ratio = 0.2),
        run_time = 1)

        # Wires connecting from the text to the ESP32

        wire1_1 = [[-4.3, 3.10, 0], [-2.76, 3.10, 0], [-2.76, 1.50, 0]]
        wire1_2 = [[-4.3, 2.97, 0], [-3.15, 2.97, 0], [-3.15, 1.50, 0]]
        wire2_1 = [[-4.3, -3.2, 0], [-2.76, -3.2, 0], [-2.76, -1.50, 0]]
        wire2_2 = [[-4.3, -3.07, 0], [-3.15, -3.07, 0], [-3.15, -1.50, 0]]

        wire_d1_1 = VMobject(stroke_width = 8, stroke_color = ORANGE)
        wire_d1_1.set_points_as_corners(wire1_1)

        wire_d1_2 = VMobject(stroke_width = 8, stroke_color = ORANGE)
        wire_d1_2.set_points_as_corners(wire1_2)

        wire_d2_1 = VMobject(stroke_width = 8, stroke_color = YELLOW)
        wire_d2_1.set_points_as_corners(wire2_1)

        wire_d2_2 = VMobject(stroke_width = 8, stroke_color = YELLOW)
        wire_d2_2.set_points_as_corners(wire2_2)

        self.play(
            LaggedStart(
                Create(wire_d1_1),
                Create(wire_d1_2),
                Create(wire_d2_1),
                Create(wire_d2_2),
            lag_ratio = 0.08),
        run_time = 0.7)

        # Computer shape + base w/ USBs

        computer_polygon = Polygon(
            [-1.7, -2, 0],
            [1.7, -2, 0],
            [1.7, -1.65, 0],
            [0.3, -1.65, 0],
            [0.3, -1.3, 0],
            [2, -1.3, 0],
            [2, 2, 0],
            [-2, 2, 0],
            [-2, -1.3, 0],
            [-0.3, -1.3, 0],
            [-0.3, -1.65, 0],
            [-1.7, -1.65, 0],
            color = WHITE,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        computer_polygon.shift([4.2, 1, 0])

        computer_screen = Rectangle(
            width = 3.6, height = 2.9,
            color = BLACK,
            stroke_width = 8,
            fill_opacity = 0.8
        )
        computer_screen.shift([4.2, 1.35, 0])

        computer_base = Rectangle(
            width = 4, height = 1.25,
            color = WHITE,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        computer_base.shift([4.2, -1.8, 0])

        computer_usbs = VGroup()

        for i in range(4):
            usb = VGroup()

            usb_base = Rectangle(
                width = 0.8, height = 0.35,
                color = BLACK, fill_opacity = 0.9,
                stroke_width = 8
            )
            usb.add(usb_base)

            usb_notch = Rectangle( # idk the blue thingy on the USB that makes it 1-sided
                width = 0.55, height = 0.01,
                color = BLUE_D, fill_opacity = 0.92,
                stroke_width = 8
            )
            usb_notch.shift([0, -0.05, 0])
            usb.add(usb_notch)

            usb.shift([2.85 + (i // 2), -1.55 - (0.5 * (i % 2)), 0])

            computer_usbs.add(usb)

        self.play(
            LaggedStart(
                Create(computer_polygon),
                Create(computer_base),
                Create(computer_screen),
                Create(computer_usbs),
            lag_ratio = 0.15),
        run_time = 1.2)

        # USB wire from ESP32 to the computer

        wire_head_esp = Rectangle(
            width = 0.55, height = 0.7,
            color = WHITE,
            stroke_width = 8,
            fill_opacity = 1)
        wire_head_esp.shift([-1.955, 0.52, 0])

        wire_head_pc = Rectangle(
            width = 0.8, height = 0.35,
            color = WHITE,
            stroke_width = 8,
            fill_opacity = 1)
        wire_head_pc.shift([2.85, -1.55, 0]) 

        wire_points = [
            [-1.7, 0.52, 0],
            [0.3, 0.52, 0],
            [0.3, -1.55, 0],
            [2.45, -1.55, 0]
        ]

        usb_wire = VMobject(
            color = WHITE,
            fill_opacity = 0,
            stroke_width = 30
        )
        usb_wire.set_points_as_corners(wire_points)

        self.play(
            LaggedStart(
                Create(wire_head_esp),
                Create(usb_wire),
                Create(wire_head_pc),
            lag_ratio = 0.25),
        run_time = 1)

        # Text on the computer monitor

        text_esp = Text("ESP32_S3_USB_OTG", font_size = 25, color = GREY, font = "Segoe UI")
        text_esp.shift([[4.2, 1.95, 0]])

        text_devices = Paragraph("Mouse &", "Keyboard", font_size = 50, color = WHITE)
        text_devices.shift([[4.2, 1.05, 0]])

        self.play(
            LaggedStart(
                Write(text_esp),
                Write(text_devices),
            lag_ratio = 0.3),
        run_time = 1)

        self.wait()

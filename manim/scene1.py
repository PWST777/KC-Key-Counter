from manim import *

class Section1(Scene):
    def construct(self):

        # Install the 'LCD Dot Matrix HD44780U' font here: https://fontstruct.com/fontstructions/show/476121/lcd_dot_matrix_hd44780u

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
        
        # Computer shape + inner text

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
        computer_polygon.shift([-3, 1.5, 0])

        computer_screen = Rectangle(
            width = 3.6, height = 2.9,
            color = BLACK,
            stroke_width = 8,
            fill_opacity = 0.8
        )
        computer_screen.shift([-3, 1.85, 0])

        counter_text = Text("9341", font_size = 105)
        counter_text.shift([-3, 1.85, 0])

        # ESP32 Shape + Details

        esp32_width = 2
        esp32_height = 3.5

        esp32_base = RoundedRectangle(
            width = esp32_width, 
            height = esp32_height,
            corner_radius = 0.2,
            stroke_width = 8,
            fill_opacity = 0.2
        )
        esp32_base.shift([3, -1, 0])

        esp32_pinHoles = VGroup()

        hole_radius = 0.15
        holesPerColumn = 12
        
        for c in range(2) : # 2 sides
            for r in range(holesPerColumn):
                hole = Circle(
                    radius = 0.1,
                    stroke_width = 8,
                    fill_opacity = 0,
                    color = YELLOW
                )

                hole.move_to([
                    (-(esp32_width - 0.3 - hole_radius) / 2) + (esp32_width - 0.3 - hole_radius) * c,
                    ((esp32_height - 0.3 - hole_radius) / 2) - ((esp32_height - 0.3 - hole_radius) / (holesPerColumn - 1) * r), 0
                ])

                esp32_pinHoles.add(hole)
        esp32_pinHoles.shift([3, -1, 0])

        esp32_processor = Rectangle(
            width = 1.1, height = 1.1,
            color = GREY,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        esp32_processor.shift([3, 0, 0])

        esp32_usbPort = Rectangle(
            width = 0.6, height = 0.4,
            color = GREY,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        esp32_usbPort.shift([3, -2.55, 0])

        # Play the animations for all the objects so far

        self.play(
            LaggedStart( # Computer Shape + screen
                Create(computer_polygon),
                Create(computer_screen),
                lag_ratio = 0.3),

            LaggedStart( # ESP32 shape + details
                Create(esp32_base),
                Create(esp32_pinHoles),
                Create(esp32_processor),
                Create(esp32_usbPort),
                lag_ratio = 0.3),

            run_time = 1)

        # Blue wire

        points = [
            [-3, -0.7, 0],
            [-3, -1.7, 0],
            [1.8, -1.7, 0]
        ]

        shape = VMobject(stroke_width = 8, fill_opacity = 0, color = BLUE)
        shape.set_points_as_corners(points)

        self.play(Create(shape), run_time = 0.4)
        
        # Counter text from before

        self.play(Write(counter_text), run_time = 1)

        # LCD Screen layers

        lcd_pcbBase = Rectangle(
            width = 5, height = 2,
            color = GREEN,
            stroke_width = 8,
            fill_opacity = 0.2
        )
        lcd_pcbBase.shift([2.5, 2.5, 0])

        lcd_screenBorder = RoundedRectangle(
            width = 4.5, height = 1.65,
            color = BLACK,
            corner_radius = 0.1,
            stroke_width = 8,
            fill_opacity = 0.6
        )
        lcd_screenBorder.shift([2.5, 2.5, 0])

        lcd_screen = RoundedRectangle(
            width = 4.25, height = 1.4,
            color = PURE_BLUE,
            corner_radius = 0.1,
            stroke_width = 8,
            fill_opacity = 0.6
        )
        lcd_screen.shift([2.5, 2.5, 0])

        # Text content is 4 U+0953 characters with spaces inbetween
        lcd_characters = VGroup()
        
        for i in range(4):
            char = Text("॓", font_size = 80, font = "LCD Dot Matrix HD44780U", color = PURPLE, fill_opacity = 0.2)
            char.move_to([-1.2 + (0.84 * i), 0, 0])
            lcd_characters.add(char)

        lcd_characters.shift([2.5, 2.5, 0])

        # Animate the LCD screen layers

        self.play(
            LaggedStart(
                Create(lcd_pcbBase),
                Create(lcd_screenBorder),
                Create(lcd_screen),
                Create(lcd_characters),
                lag_ratio = 0.3
            ), 
        run_time = 1)

        # Red wire

        points = [
            [3, 0.95, 0],
            [3, 1.35, 0]
        ]

        shape = VMobject(stroke_width = 8, fill_opacity = 0, color = RED)
        shape.set_points_as_corners(points)

        self.play(Create(shape), run_time = 0.4)

        # LCD display text

        display_text = Text("9341", font_size = 80, font = "LCD Dot Matrix HD44780U")
        display_text.shift([2.5, 2.5, 0])

        self.play(Write(display_text), run_time = 1)

        self.wait()

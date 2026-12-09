from manim import *

class Section4(Scene):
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
        
        # Keycap shape + text

        kc_path = [ # <-- !!! KC REFERENCE
            [-1, 1, 0],
            [1, 1, 0],
            [1, -0.2, 0],
            [-1, -0.2, 0],
            [-1, 1, 0],
            [-1, 0.9, 0],
            [-1.2, 0.4, 0],
            [-1.2, -1, 0],
            [1.2, -1, 0],
            [1.2, 0.4, 0],
            [1, 0.9, 0],
            [1, -0.2, 0],
            [1.2, -1, 0],
            [-1.2, -1, 0],
            [-1, -0.2, 0],
        ]

        kc_base_path = [
            [-1.3, 0.6, 0],
            [-1.4, 0.6, 0],
            [-1.4, -1.4, 0],
            [1.4, -1.4, 0],
            [1.4, 0.6, 0],
            [1.3, 0.6, 0],
        ]

        keycap = VMobject(color = WHITE, stroke_width = 8, fill_opacity = 0)
        keycap.set_points_as_corners(kc_path)
        keycap.shift([-5, 0, 0])

        keycap_base = VMobject(color = WHITE, stroke_width = 8, fill_opacity = 0)
        keycap_base.set_points_as_corners(kc_base_path)
        keycap_base.shift([-5, 0, 0])

        keycap_text = Text("Keystroke", font_size = 40)
        keycap_text.shift([-5, 2.4, 0])

        self.play(
            Create(keycap), 
            Create(keycap_base),
            Write(keycap_text),
        run_time = 1)

        # Computer shape + Computer text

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
        computer_polygon.shift([4.4, 0, 0]).scale(0.95)

        computer_screen = Rectangle(
            width = 3.6, height = 2.9,
            color = BLACK,
            stroke_width = 8,
            fill_opacity = 0.8
        )
        computer_screen.shift([4.4, 0.35, 0]).scale(0.95)

        computer_text = Text("Computer", font_size = 40)
        computer_text.shift([4.4, 2.4, 0])

        self.play(
            LaggedStart(
                Create(computer_polygon), 
                Create(computer_screen), 
                Write(computer_text), 
            lag_ratio = 0.1),
        run_time = 1)

        # Arrow going to ... to another arrow

        inbetween = Text("...", font_size = 100, color = GREY)
        inbetween.shift([-0.6, 0, 0])

        arrow1 = Arrow(start = [-3.5, 0, 0], end = [-1.1, 0, 0], stroke_width = 16, tip_length = 0.5)
        arrow2 = Arrow(start = [-0.1, 0, 0], end = [2.3, 0, 0], stroke_width = 16, tip_length = 0.5)

        self.play(
            LaggedStart(
                Create(arrow1),
                Write(inbetween),
                Create(arrow2),
            lag_ratio = 0.2),
        run_time = 0.8)

        # Key being pressed & text appearing on the screen

        kc_presssed_text = Text("Key was pressed", font_size = 30)
        kc_presssed_text.shift([-5, -2.4, 0])

        self.play(
            LaggedStart(
                AnimationGroup(
                    keycap.animate.shift([0, -0.2, 0]).set_color(BLUE),
                    keycap_base.animate.set_color(BLUE)
                ),
                Write(kc_presssed_text),
            lag_ratio = 0.2),
        run_time = 0.7)

        self.wait(0.2)

        # Input registered + text on the screen

        input_screen_text = Text("A", font = "Arial", font_size = 60)
        input_screen_text.shift([3.1, 0.35, 0])

        k_registered_text = Text("Input registered", font_size = 30)
        k_registered_text.shift([4.4, -2.4, 0])

        self.play(Write(input_screen_text), run_time = 0.2)
        self.play(Write(k_registered_text), run_time = 0.5)

        # Delay text below ...

        delay_text = Text("(~1ms Delay)", font_size = 62, color = GREY)
        delay_text.shift([-0.6, -1.1, 0])

        self.play(Write(delay_text), run_time = 0.8)

        self.wait()

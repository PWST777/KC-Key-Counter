from manim import *

class Section5(Scene):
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
        
        # Sender text + generate the 2 serial channel lines

        sender_text = Text("Sender\nESP32-S3", font_size = 50)
        sender_text.shift([5.3, 3.1, 0])

        self.play(Write(sender_text), run_time = 0.7)

        # Main wire arrow from Sender to both serial sections

        main_wire = Arrow(start = [3.6, 3.1, 0], end = [-3.1, 3.1, 0])
        self.play(Create(main_wire), run_time = 0.6)

        # Serial channel texts

        s1_text = Text("Serial 1", color = LIGHT_BROWN, font_size = 40)
        s1_desc = Text("Mouse", color = DARK_BROWN, font_size = 25)
        s1_text.shift([-2, 2.7, 0])
        s1_desc.shift([-2, 2.25, 0])

        s2_text = Text("Serial 2", color = YELLOW, font_size = 40)
        s2_desc = Text("Keyboard", color = YELLOW_E, font_size = 25)
        s2_text.shift([2, 2.7, 0])
        s2_desc.shift([2, 2.25, 0])

        self.play(
            LaggedStart(
                Write(s1_text),
                Write(s1_desc),
                Write(s2_text),
                Write(s2_desc),
            lag_ratio = 0.08),
        run_time = 1)

        # Individual serial wires from each section

        lines = VGroup()

        for i in range(4):
            x_offset = -2.3 + (i * 0.6)
            if i >= 2: x_offset += 2.8
            ln = Arrow(color = LIGHT_BROWN if i < 2 else YELLOW,
            start = [x_offset, 2.1, 0], end = [x_offset, -2.9, 0])

            lines.add(ln)

        self.play(
            LaggedStart(
                *[
                    Create(line)
                    for line in lines
                ],
            lag_ratio = 0.08),
        run_time = 1)

        # Main wire from both serials to the PC + PC text
        
        pc_text = Text("Computer\nvia USB", font_size = 50)
        pc_text.shift([5.3, -3.1, 0])
        
        usb_wire = Arrow(start = [-3.1, -3.1, 0], end = [3.6, -3.1, 0])
        
        self.play(
            LaggedStart(
                Create(usb_wire), 
                Write(pc_text), 
            lag_ratio = 0.1),
        run_time = 0.7)

        # Wire cutting off the serials going to ESP #4 + text

        esp4_text = Text("ESP32 #4", font_size = 50)
        esp4_text.shift([-5.3, 0, 0])

        read_text = Paragraph("Reads serial", "for inputs", alignment = "center", font_size = 30, color = GREY)
        read_text.shift([0, 0.5, 0])

        cutoff_wire = Arrow(start = [3.1, 0, 0], end = [-3.6, 0, 0])

        self.play(
            LaggedStart(
                Create(cutoff_wire), 
                Write(read_text), 
                Write(esp4_text), 
            lag_ratio = 0.1),
        run_time = 0.8)

        self.wait()

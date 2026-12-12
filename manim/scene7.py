from manim import *

class Section7(Scene):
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
        esp32_base.shift([-5, 0, 0])
        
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
        esp32_pinHoles.shift([-5, 0, 0])
        
        esp32_processor = Rectangle(
            width = 1.1, height = 1.1,
            color = GREY,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        esp32_processor.shift([-5, 1, 0])
        
        esp32_usbPort = Rectangle(
            width = 0.6, height = 0.4,
            color = GREY,
            stroke_width = 8,
            fill_opacity = 0.5
        )
        esp32_usbPort.shift([-5, -1.55, 0])
        
        self.play(
            LaggedStart(
                Create(esp32_base),
                Create(esp32_pinHoles),
                Create(esp32_processor),
                Create(esp32_usbPort),
            lag_ratio = 0.3),
        run_time = 1)

        # Leave only the processor and zoom it in more & draw the wifi logo + text over it

        # WiFi logo SVG: https://www.svgrepo.com/svg/61290/wifi-logo
        wifi_logo_outline = SVGMobject("wifi.svg", stroke_color = GREY, fill_opacity = 0, stroke_width = 6)
        wifi_logo_outline.shift([-5, 0.3, 0]).scale(0.5)

        wifi_text = Text("WiFi", stroke_width = 4, fill_opacity = 0, stroke_color = GREY, font_size = 40)
        wifi_text.shift([-5, -0.6, 0])

        self.play(
            LaggedStart(
                AnimationGroup(
                    FadeOut(esp32_base),
                    FadeOut(esp32_pinHoles),
                    FadeOut(esp32_usbPort),
                ),
                esp32_processor.animate.scale(2.5).move_to([-5, 0, 0]),
            lag_ratio = 0.1),
        run_time = 0.8)

        self.play(
            LaggedStart(
                Create(wifi_logo_outline), 
                Write(wifi_text), 
            lag_ratio = 0.2),
        run_time = 0.8)

        # Curved arrow pointing to the Youtube API + via API Key text

        # Youtube logo SVG: https://www.svgrepo.com/svg/146511/youtube-symbol
        youtube_logo = SVGMobject("youtube.svg", stroke_width = 6, stroke_color = WHITE, fill_opacity = 0, stroke_opacity = 1)
        youtube_logo.shift([5, 0.38, 0]).scale(0.9)

        yt_api_text = Text("API", stroke_width = 4, stroke_color = WHITE, fill_opacity = 0, font_size = 60)
        yt_api_text.shift([5, -0.95, 0])

        arrow1 = ArcBetweenPoints([-3.5, 0.5, 0], [3.5, 0.5, 0], radius = -8)
        arrow1.add_tip()

        self.play(
            LaggedStart(
                Create(youtube_logo),
                Write(yt_api_text),
                Create(arrow1),
            lag_ratio = 0.2), 
        run_time = 1.2)

        api_text = Text("via API key", color = GREY, font_size = 50, stroke_width = 2, stroke_color = WHITE)
        api_text.shift([0, 1.7, 0])

        self.play(Write(api_text), run_time = 1)

        # 2nd curved arrow pointing back to the processor + Channel analytics text

        arrow2 = ArcBetweenPoints([3.5, -0.5, 0], [-3.5, -0.5, 0], radius = -8)
        arrow2.add_tip()

        self.play(Create(arrow2), run_time = 0.8)

        channel_data_text = Text("Channel analytics", color = GREY, font_size = 50, stroke_width = 2, stroke_color = WHITE)
        channel_data_text.shift([0, -1.8, 0])

        self.play(Write(channel_data_text), run_time = 1)

        self.wait()

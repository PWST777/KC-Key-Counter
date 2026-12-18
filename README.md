# KC-Key-Counter

## Current State
This repository is unfinished due to the project needing more work on the PC side, changes will occur on all sides of this repository.

## Basic Info
Setup software for my KC Key counter project, a physical key counter circuit made on ESP32 boards  
Project made for the following youtube video, I reccomend watching this to understand what the project is about:

## Project Contents
This project repository contains:  
- The code used in the main circuit of the project `(C++ on ESP32)`, which can be found in the `esp32` folder
- The code used for the setup program `(C# using WinForms)`, which can be found in the `setup` folder
- Documents on how to set up this project and assemble the actual circuit, documentation on how the code works etc., which can be found in the `documentation` folder

## ESP32 Circuit Side / Functionality
This is the base of the project that actually ties the entire thing together, split into 3 different secitons:
### Input side
This is the side of the circuit that gets mouse and keyboard inputs to be processed by 3 `ESP32-S3` boards, each of them having a unique functionality:  
- **Board 1:** Reads mouse movements, clicks, and other activity, and passes it to the 3rd board via Serial;  
- **Board 2:** Reads keyboard inputs and passes them to the 3rd board via a secondary Serial;  
- **Board 3:** Gets all inputs from both the mouse and keyboard Serial and sends them over the USB serial to your computer to be processed as 1 device that acts as a keyboard and mouse;  
*(The reason I'm using 3 different boards is due to the fact that `ESP32-S3` boards have a single USB-C port that isn't also used for powering on the board (in this case the COM port))*  
### Display side  
This is the side of the circuit that displays the data on the actual displays for the user to see, this side consists of the following elements:  
- **Main board:** This board contains the main code used to count inputs, which is done by reading the serial with the mouse and keyboard inputs and also process the output for the LCD displays;  
*(This is done on a different board than our 3rd `ESP32-S3` board to minimize delay between keyboard and mouse inputs being pressed and when they actually get to the computer)*  
- **LCD Displays:** A collection of displays of different sized all used to display a different part of your stats: 3x `1602LCD` ; 1x `1604LCD` ; 1x `LCD12864`;  
*(The code does support you using I2C / SPI variants of these elements, these are the generic names for these LCD displays, some exist with more functionality on them which also work (like I2C))*
### Control side
This is the side of the circuit that can control the circuit without using the keyboard, which consists of the following elements:  
- 3 buttons - each used to change the content on the specific screen it's tied to;  
- Potentiometer - used to scroll up and down the content on the `1604LCD` screen;  

## WinForms / Computer Setup Side  
This section is not finished at the moment due to the lack of a finished version of the WinFomrs side of this project (coming soon tho i promise)

## Documentation  
These are all the documents avaliable about the KC Key Counter project: (none exist yet, these need to be made)  

- Full circuit setup guide
- Troubleshooting guide
- ESP32 side technical documentation
- Setup / Desktop side technical documentation

## Manim animations
This folder contains the python code to make animations using the `Manim` python library, these animations are present in the final youtube video(s) but don't directly contribute to the source code of this project.

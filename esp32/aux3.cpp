#include <Arduino.h>
#include "USB.h"
#include "USBHIDMouse.h"
#include "USBHIDKeyboard.h"

USBHIDMouse Mouse;
USBHIDKeyboard Keyboard;

// Mouse ESP32
HardwareSerial MouseSerial(1);

// Keyboard ESP32
HardwareSerial KeyboardSerial(2);

const uint8_t PACKET_MOUSE    = 0xAA;
const uint8_t PACKET_KEYBOARD = 0xBB;

// CLEAN UP CODE

void setup() {

    Serial.begin(115200);
    MouseSerial.begin(115200, SERIAL_8N1,
        47, // RX
        48  // TX
    );

    KeyboardSerial.begin(115200, SERIAL_8N1,
        1, // RX
        2  // TX
    );

    // Start USB HID
    Mouse.begin();
    Keyboard.begin();
    USB.begin();
    delay(1000);
}

void processMouse() {
    while (MouseSerial.available() > 0) {
        uint8_t packet = MouseSerial.read();

        // Ignore anything that isn't a mouse packet
        if (packet != PACKET_MOUSE) continue;

        // Wait for the rest of the packet
        while (MouseSerial.available() < 4) { delayMicroseconds(10); }

        uint8_t buttons = MouseSerial.read();

        int8_t x = (int8_t)MouseSerial.read();
        int8_t y = (int8_t)MouseSerial.read();
        int8_t wheel = (int8_t)MouseSerial.read();

        // Set current button state
        Mouse.buttons(buttons);

        // Apply movement
        Mouse.move(x, y, wheel);
    }
}

void processKeyboard() {

    while (KeyboardSerial.available() > 0) {

        uint8_t packet = KeyboardSerial.read();

        if (packet != PACKET_KEYBOARD) continue;

        while (KeyboardSerial.available() < 2) {
            delayMicroseconds(10);
        }

        uint8_t pressed = KeyboardSerial.read();
        uint8_t keycode = KeyboardSerial.read();

        if (pressed) {
            Keyboard.pressRaw(keycode);
        }
        else {
            Keyboard.releaseRaw(keycode);
        }
    }
}

void loop() {
    processMouse();
    processKeyboard();
}

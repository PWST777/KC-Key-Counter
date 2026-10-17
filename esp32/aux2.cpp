#include <Arduino.h>
#include "EspUsbHost.h"

EspUsbHost usb;

// Packet identifier
const uint8_t PACKET_KEYBOARD = 0xBB;

HardwareSerial LinkSerial(1);

void setup() {

    LinkSerial.begin(115200, SERIAL_8N1, 1, 2);

    delay(1000);

    usb.onKeyboardState([](const EspUsbHostKeyboardState &state) {

        for (uint16_t i = 0; i <= 0xFF; i++) {

            uint8_t keycode = (uint8_t)i;

            // Key was pressed
            if (state.wasPressed(keycode)) {
                LinkSerial.write(PACKET_KEYBOARD);
                LinkSerial.write(1);
                LinkSerial.write(keycode);
            }

            // Key was released
            if (state.wasReleased(keycode)) {
                LinkSerial.write(PACKET_KEYBOARD);
                LinkSerial.write(0);
                LinkSerial.write(keycode);
            }
        }
    });
}

void loop() {
}

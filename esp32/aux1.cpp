#include <Arduino.h>
#include "EspUsbHost.h"

EspUsbHost usb;

// Packet identifier
const uint8_t PACKET_MOUSE = 0xAA;

HardwareSerial LinkSerial(1);

void setup() {
    LinkSerial.begin(115200, SERIAL_8N1, 1, 2);
    delay(1000);
    usb.begin();
    LinkSerial.write(PACKET_MOUSE);
    LinkSerial.write(0x69);
    LinkSerial.write(0x69);
    LinkSerial.write(0x69);
    usb.onMouse([](const EspUsbHostMouseEvent &event) {

        // Send packet identifier
        LinkSerial.write(PACKET_MOUSE);

        // Current button state
        LinkSerial.write(event.buttons);

        // Mouse movement
        LinkSerial.write((uint8_t)event.x);
        LinkSerial.write((uint8_t)event.y);

        // Mouse wheel
        LinkSerial.write((uint8_t)event.wheel);
    });

    if (!usb.begin()) {
        Serial.println("EX: USB Host failed");
        return;
    }
}
    
void loop() {
}

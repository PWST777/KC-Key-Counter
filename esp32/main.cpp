#include <LiquidCrystal.h>
#include <LiquidCrystal_I2C.h>
#include <U8g2lib.h>
#include <Wire.h>
#include <Adafruit_PCF8574.h>
#include <Preferences.h>
#include <nvs_flash.h>
#include "nvs.h"
#include <math.h>
#include <string.h>
#include <WiFi.h>
#include <HTTPClient.h>
#include <ArduinoJson.h>
#include <cstring>
#include <time.h>

// ! PIN SETUP ! (for any pin left empty, for the LCDs assign the value '-1')

// Universal Pins | (Will be used on all devices as they shouldn't be unique)
// ---------------------------------------------------------------------------------------------------- //
#define ESP_SDA 21
#define ESP_SCL 22

#define UNIV_D0 -1
#define UNIV_D1 -1
#define UNIV_D2 -1
#define UNIV_D3 -1
#define UNIV_D4 23
#define UNIV_D5 13
#define UNIV_D6 14
#define UNIV_D7 25

#define UNIV_RS 26

// 128x64 Display
// ---------------------------------------------------------------------------------------------------- //
#define DISPLAY_SPI_MODE true
#define FLIPPED_DISPLAY true // If true, it flips screen content by 180 degrees

#if DISPLAY_SPI_MODE // ================ SPI ================ //
#define DISPLAY_SCLK 5
#define DISPLAY_SD  27 // (or MOSI)
#define DISPLAY_CS  19

#else // ===================== Parallel ===================== //
#define DISPLAY_EN 23;
#define DISPLAY_CS 22;
#endif

// LCD No. 1 Setup (16x2)
// ---------------------------------------------------------------------------------------------------- //
#define LCD_1_I2C_MODE false

#if LCD_1_I2C_MODE // ================ I2C ================ //
#define LCD_1_ADRESS -1

#else // ==================== Parallel ==================== //
#define LCD_1_FOUR_PIN_MODE true // Defines if the LCD uses 4 data pins instead of 8
#define LCD_1_E 16
#endif

// LCD No. 2 Setup (16x2)
// ---------------------------------------------------------------------------------------------------- //
#define LCD_2_I2C_MODE false

#if LCD_2_I2C_MODE // ================ I2C ================ //
#define LCD_2_ADRESS -1

#else // ==================== Parallel ==================== //
#define LCD_2_FOUR_PIN_MODE true // Defines if the LCD uses 4 data pins instead of 8
#define LCD_2_E 17
#endif

// LCD No. 3 Setup (16x4)
// ---------------------------------------------------------------------------------------------------- //
#define LCD_3_I2C_MODE false

#if LCD_3_I2C_MODE // ================ I2C ================ //
#define LCD_3_ADRESS -1

#else // ==================== Parallel ==================== //
#define LCD_3_FOUR_PIN_MODE true // Defines if the LCD uses 4 data pins instead of 8
#define LCD_3_E 18
#endif

// LCD No. 4 Setup (16x2)
// ---------------------------------------------------------------------------------------------------- //
#define LCD_4_I2C_MODE true

#if LCD_4_I2C_MODE // ================ I2C ================ //
#define LCD_4_ADRESS 0x27

#else // ==================== Parallel ==================== //
#define LCD_4_FOUR_PIN_MODE true // Defines if the LCD uses 4 data pins instead of 8
#define LCD_4_E -1
#endif

// Serial Pins | Pins used for the 2 devices on RX/TX serial
// ---------------------------------------------------------------------------------------------------- //
#define KEYBOARD_SERIAL_RX 32
#define KEYBOARD_SERIAL_TX 4
#define MOUSE_SERIAL_RX 34
#define MOUSE_SERIAL_TX 35

// Other Peripherals
// ---------------------------------------------------------------------------------------------------- //
#define POTENTIOMETER_PIN 33 // needs to have ADC

// Buttons / PCF8574 Expander setup
// ---------------------------------------------------------------------------------------------------- //
#define USES_PCF_EXPANDER true

#if USES_PCF_EXPANDER // ===== Buttons on PCF8574 Pins ===== //
#define PCF_I2C_ADRESS 0x20

#define BUTTON1_PCF_PIN 0
#define BUTTON2_PCF_PIN 1
#define BUTTON3_PCF_PIN 2

#else // =========== Buttons on ESP32 GPIO Pins ============ //
#define BUTTON1_PIN -1
#define BUTTON2_PIN -1
#define BUTTON3_PIN -1
#endif

// Program Settings
// ---------------------------------------------------------------------------------------------------- //
#define MAX_SAVE_POSITIONS_NVS 100 // Max number of save positions in NVS
#define I2C_WIRE_SPEED 400000 // Defalut: 100000, anything more than 400k-500k may not work

// This data is not here at the moment due to uhh i dont want to leak my shit (DON'T FORGET YOU DELETED THIS STUPID ASS)
#define WIFI_SSID ""
#define WIFI_PASSWORD ""
#define API_KEY ""
#define CHANNEL_ID ""
#define TIME_SERVER ""

Preferences prefs;
HTTPClient http;
nvs_stats_t stats;
time_t now;
bool timeInitialised = false;

#if USES_PCF_EXPANDER
Adafruit_PCF8574 pcf;
#endif

// Input Serials (Mouse & Keyboard)
HardwareSerial serialMouse(1); 
HardwareSerial serialKeyboard(2); 

// Button & Potentiometer States
bool button1, button2, button3;
uint64_t b1hold, b2hold, b3hold; // Tracks press time to calculate hold time
bool b1enabled, b2enabled, b3enabled;
uint16_t potValue; // Absolute value: 0 - 4095
uint8_t potValueDivided, lastPotPosition;

// Packet identifiers
const uint8_t PACKET_MOUSE    = 0xAA;
const uint8_t PACKET_KEYBOARD = 0xBB;

uint8_t lastMouseButtons = 0x00;

uint32_t mouseCount = 0;
uint32_t keyCount = 0;
uint32_t sessionTotal = 0;

uint64_t totalTime = 0;

uint64_t secondTimer = 0;
bool halfSecond = false; // Calls secondUpdate2()

uint8_t saveTimer = 255;
int16_t idleTimer = 0;
int16_t keyCounter = 0;

// Variable used to point what position to save data in NVS
uint16_t savePos = 0;
uint32_t bestOrderIndex = 0;
uint64_t lastSaveTime = 0;

uint16_t level = 1;
uint64_t xp = 0;
uint64_t needExp = 10000;

uint8_t updateDisplayCount = 30;
// Not a timer, saves the last millis() value and makes a difference
int64_t lvUpMenuCooldown = -20000;

bool TwoSecondCounter = false;

bool HTTPrequested = false;

const uint8_t Display3_totalLines = 20;
const uint8_t Display3_lineCharacters = 33; // 32 + 1 for '/0'
char YoutubeStatus[Display3_totalLines][Display3_lineCharacters];
int8_t lineCharCount[Display3_totalLines];
int8_t lineScrollPosition[Display3_totalLines];
bool lineScrollDirection[Display3_totalLines]; // left - false | right - true

bool WiFi_on;

struct channelData {
  String name;
  String uploadsPlaylist;

  uint64_t subscribers;
  uint64_t views;
  uint64_t videoCount;
};

channelData Channel;

struct videoData {
  bool exists = false;

  String ID;
  String title;
  String uploadDate;

  uint64_t secondsSinceUpload;

  uint64_t views;
  uint64_t likes;
  uint64_t comments;
};

struct videoData latestVideo;
struct videoData latestShort;

// All possible phases for the level up screen
enum lvUpEffect {
  DisplayLvValue,
  FlashDontDisplay,
  Remove1stDigit,
  Remove2ndDigit,
  Remove3rdDigit
};

enum lvUpEffect lastEffect = FlashDontDisplay;
enum lvUpEffect selectedEffect = DisplayLvValue;

enum USBOutputFormat {
  WithIndications,
  Direct_Newline,
  Direct
};

// Data stream commands (requests USB data in the specified format 1 time / second)
bool USBDataStream = false;
enum USBOutputFormat streamType;

// String variable used to get serial requests for USB data
String serialCommand;

enum Display1Content {
  Keys_Clicks,
  Total_Session
};

enum Display1Content currentContent1 = Keys_Clicks;

enum Display3Content {
  ConnectingWiFi,
  Failed,
  GettingAnalytics,
  YoutubeStatusMenu,
  NoSetup
};

enum Display3Content currentContent3 = ConnectingWiFi;

enum Display4Content {
  Timer,
  Stopwatch,
  SetTimer,
  KeyPerSecond,
  OnlyKey,
  OnlyMouse,
  SaveDataManage,
  SaveDataManage2
};

enum Display4Content currentContent4 = KeyPerSecond;

enum Display5Content {
  LevelUpMenu,
  LevelDisplay
};

enum Display5Content currentContent5 = LevelDisplay;

// 3 Lines * 16 Characters + 1 null terminator
char errorMessage[49];

uint8_t WiFiDotAnimationFrame;

bool timerRunning = false;
int32_t timerTime = 18;
int32_t timerStartTime = 18;
uint8_t lastTimerProgress96; // Used to only update timer when this value changes
bool timerFlickerState = false; // This is a variable used to keep track of flicker state (NOT a setting)

bool stopwatchRunning = false;
int32_t stopwatchTime = 0;
bool stopwatchFlickerState = false;

enum TimerValueSetting {
  Seconds,
  Minutes,
  Hours
};

enum TimerValueSetting selectedValueSetting = Seconds;
bool timerSettingFlicker = false;
uint8_t setHours, setMinutes, setSeconds;
uint64_t holdTimer;

uint8_t keyPerSecondCount = 0;
uint8_t keysPerSecond = 0;
uint8_t kpsHistory[12];

uint8_t mousePerSecondCount = 0;
uint8_t mousePerSecond = 0;
uint8_t mpsHistory[12];

enum ExpectedSaveValue {
  s_SET_SAVE,
  s_keys,
  s_clicks,
  s_totalTime,
  s_bestOrderIndex,
  s_savePosition
};

enum HelpSection {
  MainHelp,
  DataRequests,
  DataStreams,
  NVSData,
  SetSaveData,
  WipeNVS,
  Invalid
};

bool confirmWipeNVS = false;

// LCD Custom Characters
uint8_t charFill1[8] = { 0b10000, 0b10000, 0b10000, 0b10000, 0b10000, 0b10000, 0b10000, 0b00000 };
uint8_t charFill2[8] = { 0b11000, 0b11000, 0b11000, 0b11000, 0b11000, 0b11000, 0b11000, 0b00000 };
uint8_t charFill3[8] = { 0b11100, 0b11100, 0b11100, 0b11100, 0b11100, 0b11100, 0b11100, 0b00000 };
uint8_t charFill4[8] = { 0b11110, 0b11110, 0b11110, 0b11110, 0b11110, 0b11110, 0b11110, 0b00000 };
uint8_t charFill5[8] = { 0b11111, 0b11111, 0b11111, 0b11111, 0b11111, 0b11111, 0b11111, 0b00000 };
uint8_t charVertical1[8] = { 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b11111, 0b11111 };
uint8_t charVertical2[8] = { 0b00000, 0b00000, 0b00000, 0b00000, 0b11111, 0b11111, 0b11111, 0b11111 };
uint8_t charVertical3[8] = { 0b00000, 0b00000, 0b11111, 0b11111, 0b11111, 0b11111, 0b11111, 0b11111 };
uint8_t smallWiFiDot[8] = { 0b00000, 0b00000, 0b00100, 0b01110, 0b00100, 0b00000, 0b00000, 0b00000 };
uint8_t rombusStar[8] = { 0b00000, 0b00100, 0b01110, 0b11111, 0b01110, 0b00100, 0b00000, 0b00000 };
uint8_t upArrow[8] = { 0b00100, 0b01110, 0b10101, 0b00100, 0b00100, 0b00100, 0b00100, 0b00000 };
uint8_t viewIcon[8] = { 0b00000, 0b00101, 0b01010, 0b10000, 0b00000, 0b10101, 0b11111, 0b00000 };
uint8_t likeIcon[8] = { 0b01000, 0b10100, 0b10110, 0b10001, 0b10011, 0b10001, 0b01110, 0b00000 };
uint8_t commentIcon[8] = { 0b00000, 0b01110, 0b10001, 0b10001, 0b10001, 0b01010, 0b01100, 0b00000 };
uint8_t mediumWiFiDot[8] = { 0b00000, 0b00000, 0b01110, 0b01110, 0b01110, 0b00000, 0b00000, 0b00000 };
uint8_t largeWiFiDot[8] = { 0b00000, 0b01110, 0b11111, 0b11111, 0b11111, 0b01110, 0b00000, 0b00000 };
uint8_t timerCircle1[8] = { 0b00000, 0b00000, 0b00011, 0b00111, 0b00111, 0b01110, 0b01110, 0b01110 };
uint8_t timerCircle2[8] = { 0b00100, 0b11111, 0b11111, 0b11111, 0b10001, 0b00000, 0b00000, 0b00000 };
uint8_t timerCircle3[8] = { 0b00000, 0b00000, 0b11000, 0b11100, 0b11100, 0b01110, 0b01110, 0b01110 };
uint8_t timerCircle4[8] = { 0b01110, 0b01110, 0b01110, 0b00111, 0b00111, 0b00011, 0b00000, 0b00000 };
uint8_t timerCircle5[8] = { 0b00000, 0b00000, 0b00000, 0b10001, 0b11111, 0b11111, 0b11111, 0b00100 };
uint8_t timerCircle6[8] = { 0b01110, 0b01110, 0b01110, 0b11100, 0b11100, 0b11000, 0b00000, 0b00000 };

// Graphic Images (Each image is stored in 8 byte arrays and each byte represents 8 pixels making an 8x8 zone) | if a zone doesn't have an array, then it's empty
// Back Layer 1 Reference (Used for the empty curved progressbar & Lv text)
const uint8_t backRef00_0[8] = { 0b00000000, 0b00000000, 0b00111100, 0b00100100, 0b00100100, 0b00100100, 0b00100100, 0b00100100 };
const uint8_t backRef05_0[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000011 };
const uint8_t backRef06_0[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000001, 0b00011110, 0b11100000, 0b00000000 };
const uint8_t backRef07_0[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00011111, 0b11100000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t backRef08_0[8] = { 0b00000000, 0b00000000, 0b11111111, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 }; // use on zones (8,0) ~ (14,0)
const uint8_t backRef15_0[8] = { 0b00000000, 0b00000000, 0b11111100, 0b00000100, 0b00000100, 0b00001000, 0b00001000, 0b00001000 };
const uint8_t backRef00_1[8] = { 0b00100100, 0b00100100, 0b00100100, 0b00100100, 0b00100100, 0b00100100, 0b00100100, 0b00100100 };
const uint8_t backRef01_1[8] = { 0b00000000, 0b00000001, 0b00000001, 0b00000001, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t backRef02_1[8] = { 0b00000000, 0b11100000, 0b00100000, 0b00010000, 0b10010000, 0b10001000, 0b01001000, 0b01000100 };
const uint8_t backRef03_1[8] = { 0b00001111, 0b00001001, 0b00010001, 0b00010010, 0b00100010, 0b00100100, 0b01000100, 0b01001000 };
const uint8_t backRef04_1[8] = { 0b00000000, 0b00000000, 0b00000001, 0b00000010, 0b00001100, 0b00010000, 0b01100000, 0b10000000 };
const uint8_t backRef05_1[8] = { 0b00001100, 0b01110000, 0b10000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t backRef06_1[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000011, 0b00011100, 0b01100000 };
const uint8_t backRef07_1[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000011, 0b00111100, 0b11000000, 0b00000000, 0b00000000 };
const uint8_t backRef08_1[8] = { 0b00000000, 0b00000000, 0b00000000, 0b11111111, 0b00000000, 0b00000000, 0b00000000, 0b00000000 }; // use on zones (8,1) ~ (14,1)
const uint8_t backRef15_1[8] = { 0b00001000, 0b00010000, 0b00010000, 0b11110000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t backRef00_2[8] = { 0b00100100, 0b00100100, 0b00100100, 0b00100100, 0b00100100, 0b00100111, 0b00100000, 0b00100000 };
const uint8_t backRef01_2[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b11111111, 0b00000001, 0b00000001 };
const uint8_t backRef02_2[8] = { 0b00100100, 0b00100010, 0b00010010, 0b00010001, 0b00001001, 0b00001000, 0b00000000, 0b00000011 };
const uint8_t backRef03_2[8] = { 0b01000001, 0b10000110, 0b10001000, 0b00010000, 0b00100000, 0b01000000, 0b10000000, 0b00000000 };
const uint8_t backRef04_2[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000011, 0b00001100, 0b00010000 };
const uint8_t backRef05_2[8] = { 0b00000001, 0b00001110, 0b00010000, 0b01100000, 0b10000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t backRef06_2[8] = { 0b10000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t backRef00_3[8] = { 0b00111111, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t backRef01_3[8] = { 0b11111111, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000001 };
const uint8_t backRef02_3[8] = { 0b00000100, 0b00001000, 0b00001000, 0b00010000, 0b00100000, 0b01000000, 0b10000000, 0b00000000 };
const uint8_t backRef03_3[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000001, 0b00000110, 0b00001000, 0b00010000, 0b00100000 };
const uint8_t backRef04_3[8] = { 0b00100000, 0b01000000, 0b10000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t backRef01_4[8] = { 0b00000001, 0b00000010, 0b00000100, 0b00001000, 0b00001000, 0b00010000, 0b00010000, 0b00100000 };
const uint8_t backRef02_4[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000001, 0b00000010, 0b00000100, 0b00000100, 0b00001000 };
const uint8_t backRef03_4[8] = { 0b00100000, 0b01000000, 0b10000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t backRef00_5[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000001, 0b00000001, 0b00000010 };
const uint8_t backRef01_5[8] = { 0b00100000, 0b01000000, 0b10000000, 0b10000000, 0b10000000, 0b00000000, 0b00000000, 0b00000001 };
const uint8_t backRef02_5[8] = { 0b00010000, 0b00100000, 0b00100000, 0b01000000, 0b01000000, 0b01000000, 0b10000000, 0b00000000 };
const uint8_t backRef00_6[8] = { 0b00000010, 0b00000100, 0b00000100, 0b00000100, 0b00000100, 0b00001000, 0b00010000, 0b00010000 };
const uint8_t backRef01_6[8] = { 0b00000001, 0b00000001, 0b00000010, 0b00000010, 0b00000010, 0b00000100, 0b00001000, 0b00001000 };
const uint8_t backRef00_7[8] = { 0b00010000, 0b00010000, 0b00010000, 0b00100000, 0b00100000, 0b00111111, 0b00000000, 0b00000000 };
const uint8_t backRef01_7[8] = { 0b00001000, 0b00001000, 0b00001000, 0b00010000, 0b00010000, 0b11110000, 0b00000000, 0b00000000 };
// Fill Layer 2 Reference (Used for filling the curved progress bar) !!(ALL ZONES HAVE A (4, 4) OFFSET)!!
const uint8_t fillRef04_0[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000111 };
const uint8_t fillRef05_0[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000001, 0b00001111, 0b00111111, 0b11111111, 0b11111111 };
const uint8_t fillRef06_0[8] = { 0b00000000, 0b00000001, 0b00011111, 0b11111111, 0b11111111, 0b11111111, 0b11111111, 0b11111100 };
const uint8_t fillRef07_0[8] = { 0b00001111, 0b11111111, 0b11111111, 0b11111111, 0b11111111, 0b11111111, 0b11000000, 0b00000000 };
const uint8_t fillRef08_0[8] = { 0b11111111, 0b11111111, 0b11111111, 0b11111111, 0b11111111, 0b11111111, 0b00000000, 0b00000000 }; // use on zones (8,0) ~ (13,0)
const uint8_t fillRef14_0[8] = { 0b11111111, 0b11111110, 0b11111110, 0b11111110, 0b11111110, 0b11111100, 0b00000000, 0b00000000 };
const uint8_t fillRef03_1[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000001, 0b00000111, 0b00001111, 0b00011111, 0b01111111 };
const uint8_t fillRef04_1[8] = { 0b00011111, 0b00111111, 0b11111111, 0b11111111, 0b11111111, 0b11111110, 0b11111000, 0b11110000 };
const uint8_t fillRef05_1[8] = { 0b11111111, 0b11111110, 0b11111000, 0b11100000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t fillRef06_1[8] = { 0b11000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t fillRef02_2[8] = { 0b00000000, 0b00000001, 0b00000011, 0b00000111, 0b00001111, 0b00111111, 0b00111111, 0b01111111 };
const uint8_t fillRef03_2[8] = { 0b11111111, 0b11111111, 0b11111110, 0b11111100, 0b11111000, 0b11110000, 0b11100000, 0b10000000 };
const uint8_t fillRef04_2[8] = { 0b11000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t fillRef01_3[8] = { 0b00000000, 0b00000001, 0b00000011, 0b00000111, 0b00000111, 0b00001111, 0b00011111, 0b00111111 };
const uint8_t fillRef02_3[8] = { 0b11111111, 0b11111110, 0b11111100, 0b11111000, 0b11111000, 0b11110000, 0b11100000, 0b11000000 };
const uint8_t fillRef00_4[8] = { 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000001, 0b00000011, 0b00000011 };
const uint8_t fillRef01_4[8] = { 0b00111111, 0b01111111, 0b01111111, 0b11111110, 0b11111100, 0b11111000, 0b11111000, 0b11110000 };
const uint8_t fillRef02_4[8] = { 0b10000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t fillRef00_5[8] = { 0b00000011, 0b00000111, 0b00000111, 0b00001111, 0b00001111, 0b00011111, 0b00011111, 0b00011111 };
const uint8_t fillRef01_5[8] = { 0b11110000, 0b11110000, 0b11100000, 0b11000000, 0b11000000, 0b11000000, 0b10000000, 0b10000000 };
const uint8_t fillRef00_6[8] = { 0b00011111, 0b00111111, 0b01111110, 0b01111110, 0b01111110, 0b01111110, 0b01111110, 0b11111100 };
const uint8_t fillRef01_6[8] = { 0b10000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
// Level up background Reference (Used on the level up screen)
const uint8_t levRef00_0[8] = { 0b11111111, 0b10000001, 0b10111101, 0b10100100, 0b00100100, 0b10100100, 0b10100100, 0b10100100 };
const uint8_t levRef01_0[8] = { 0b01110111, 0b11111111, 0b11011010, 0b11000000, 0b00001110, 0b00010001, 0b00100000, 0b01001100 };
const uint8_t levRef02_0[8] = { 0b11111111, 0b01111111, 0b10010011, 0b00000000, 0b11110001, 0b10010001, 0b10001010, 0b11001010 };
const uint8_t levRef03_0[8] = { 0b11111111, 0b11001111, 0b00100111, 0b00000000, 0b11100111, 0b00101000, 0b00110000, 0b01100110 };
const uint8_t levRef04_0[8] = { 0b11100111, 0b00000000, 0b01111000, 0b01001000, 0b01001000, 0b11001000, 0b01001001, 0b01001000 };
const uint8_t levRef05_0[8] = { 0b11111101, 0b00000000, 0b11011110, 0b00010010, 0b10010010, 0b10010010, 0b00010010, 0b00010010 };
const uint8_t levRef06_0[8] = { 0b11011101, 0b00000011, 0b11110000, 0b10010111, 0b10010000, 0b10011111, 0b10010000, 0b10010000 };
const uint8_t levRef07_0[8] = { 0b10111100, 0b11111111, 0b10111010, 0b10000100, 0b00000000, 0b10010000, 0b01000000, 0b00100100 };
const uint8_t levRef08_0[8] = { 0b11111111, 0b01011001, 0b10010111, 0b00110101, 0b10000010, 0b01110000, 0b11010000, 0b00000000 };
const uint8_t levRef09_0[8] = { 0b10011011, 0b11111101, 0b00010111, 0b11100011, 0b10101101, 0b00100100, 0b00010010, 0b00100010 }; // Use also for 15, 0
const uint8_t levRef10_0[8] = { 0b11011110, 0b11110110, 0b11111010, 0b01011000, 0b11000010, 0b00011100, 0b00000001, 0b00100000 };
const uint8_t levRef11_0[8] = { 0b10110111, 0b10111111, 0b11011111, 0b00111001, 0b00001010, 0b01101100, 0b00001000, 0b00010000 }; // Use also for 14, 0
const uint8_t levRef12_0[8] = { 0b11111111, 0b11111111, 0b10100110, 0b10011011, 0b00111100, 0b00101000, 0b00001010, 0b00000000 };
const uint8_t levRef13_0[8] = { 0b11011111, 0b11110010, 0b11011111, 0b10010001, 0b00000011, 0b01000100, 0b00000000, 0b00000110 };
const uint8_t levRef00_1[8] = { 0b10100100, 0b10100100, 0b10100111, 0b10100000, 0b10100000, 0b10111111, 0b10000000, 0b01110000 };
const uint8_t levRef01_1[8] = { 0b01000000, 0b01000000, 0b11001111, 0b01100001, 0b01010001, 0b11001111, 0b00000000, 0b00000000 };
const uint8_t levRef02_1[8] = { 0b11000100, 0b10100100, 0b00100000, 0b00010001, 0b00010001, 0b00001110, 0b00000000, 0b00000000 };
const uint8_t levRef03_1[8] = { 0b01100000, 0b10100000, 0b10100111, 0b00010000, 0b00001000, 0b00000111, 0b00000000, 0b00000000 };
const uint8_t levRef04_1[8] = { 0b01001000, 0b01001000, 0b11001100, 0b11000100, 0b10100100, 0b10011100, 0b00000000, 0b00000000 };
const uint8_t levRef05_1[8] = { 0b00010010, 0b00010010, 0b00010011, 0b00010000, 0b00001000, 0b00000111, 0b00000000, 0b00000000 }; 
const uint8_t levRef06_1[8] = { 0b10010011, 0b10010011, 0b10010000, 0b00010000, 0b00110011, 0b11010010, 0b00010010, 0b00011110 };
const uint8_t levRef07_1[8] = { 0b00100000, 0b00100000, 0b00100000, 0b01000000, 0b10000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t levRef08_1[8] = { 0b00000100, 0b00000001, 0b00001010, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 }; // Use also for 14, 0
const uint8_t levRef10_1[8] = { 0b11000000, 0b10000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t levRef11_1[8] = { 0b10000000, 0b00000010, 0b00000001, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 }; // Use also for 15, 0
const uint8_t levRef12_1[8] = { 0b10000000, 0b00000001, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t levRef13_1[8] = { 0b00010000, 0b01000000, 0b01000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t levRef00_2[8] = { 0b11100000, 0b11000000, 0b01100101, 0b01010010, 0b01011100, 0b11100000, 0b11011100, 0b01001000 }; // Use also for 7, 0
const uint8_t levRef01_2[8] = { 0b10000000, 0b00000000, 0b00000000, 0b01000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t levRef00_3[8] = { 0b10010010, 0b11110000, 0b11111000, 0b11010100, 0b11011000, 0b01110000, 0b11000000, 0b10011000 };
const uint8_t levRef01_3[8] = { 0b00000000, 0b10000000, 0b01000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 }; // Use also for 7, 1
const uint8_t levRef00_4[8] = { 0b11110000, 0b11001100, 0b01111001, 0b11100100, 0b11000010, 0b01100010, 0b10110110, 0b11100110 };
const uint8_t levRef00_5[8] = { 0b10001000, 0b11110111, 0b11001000, 0b11010000, 0b11110000, 0b10010110, 0b11110010, 0b01100000 };
const uint8_t levRef01_5[8] = { 0b00000000, 0b01000000, 0b10000000, 0b00000000, 0b10100000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t levRef00_6[8] = { 0b10001000, 0b10001100, 0b11000000, 0b11101100, 0b10110100, 0b11000100, 0b11000010, 0b11001100 };
const uint8_t levRef01_6[8] = { 0b00000000, 0b00000000, 0b10000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
// 7-Segment style digit Reference - NORMAL SIZE - (Each segment used to make the 7 digit system (and we're actually gonna make them work like actual 7seg displays >:3))
const uint8_t segRefN0_0[8] = { 0b11111111, 0b11111111, 0b11111111, 0b01111111, 0b01111111, 0b00000000, 0b00000000, 0b00000000 }; // <--
const uint8_t segRefN0_1[8] = { 0b11111110, 0b11111110, 0b11111110, 0b11111100, 0b11111100, 0b00000000, 0b00000000, 0b00000000 }; // <--
const uint8_t segRefN1_0[8] = { 0b00000100, 0b00001100, 0b00011110, 0b00011110, 0b00111110, 0b00111110, 0b01111100, 0b01111100 }; // <--
const uint8_t segRefN1_1[8] = { 0b01111100, 0b01111100, 0b01111100, 0b01111100, 0b11111100, 0b11111000, 0b11111000, 0b11111000 };
const uint8_t segRefN1_2[8] = { 0b11111000, 0b11110000, 0b11100000, 0b11000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t segRefN2_0[8] = { 0b00001100, 0b00001110, 0b00011110, 0b00011110, 0b00011111, 0b00111111, 0b00111111, 0b00111110 }; // <--
const uint8_t segRefN2_1[8] = { 0b00111110, 0b00111110, 0b00111110, 0b00111110, 0b01111110, 0b01111100, 0b01111100, 0b01111100 };
const uint8_t segRefN2_2[8] = { 0b01111100, 0b11111100, 0b01111100, 0b00111000, 0b00010000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t segRefN3_0[8] = { 0b00111111, 0b01111111, 0b11111111, 0b01111111, 0b00111111, 0b00000000, 0b00000000, 0b00000000 }; // <--
const uint8_t segRefN3_1[8] = { 0b11111111, 0b11111111, 0b11111111, 0b11111111, 0b11111111, 0b00000000, 0b00000000, 0b00000000 }; // <--
const uint8_t segRefN3_2[8] = { 0b11100000, 0b11110000, 0b11111000, 0b11110000, 0b11100000, 0b00000000, 0b00000000, 0b00000000 }; // <-- ALSO used for the smaller variant
const uint8_t segRefN4_0[8] = { 0b00010000, 0b00011000, 0b00111100, 0b00111110, 0b00111110, 0b01111100, 0b01111100, 0b01111100 }; // <--
const uint8_t segRefN4_1[8] = { 0b01111100, 0b01111100, 0b01111100, 0b11111100, 0b11111000, 0b11111000, 0b11111000, 0b11111000 }; // <--
const uint8_t segRefN4_2[8] = { 0b11111000, 0b11111000, 0b11110000, 0b01110000, 0b00100000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t segRefN5_0[8] = { 0b00000010, 0b00000110, 0b00001110, 0b00011111, 0b00111111, 0b00111110, 0b00111110, 0b00111110 }; // <--
const uint8_t segRefN5_1[8] = { 0b00111110, 0b00111110, 0b00111110, 0b01111110, 0b01111100, 0b01111100, 0b01111100, 0b01111100 };
const uint8_t segRefN5_2[8] = { 0b01111100, 0b11111000, 0b01111000, 0b01110000, 0b00100000, 0b00000000, 0b00000000, 0b00000000 };
const uint8_t segRefN6_0[8] = { 0b00111111, 0b01111111, 0b01111111, 0b11111111, 0b11111111, 0b00000000, 0b00000000, 0b00000000 }; // <--
const uint8_t segRefN6_1[8] = { 0b11111100, 0b11111110, 0b11111110, 0b11111111, 0b11111111, 0b00000000, 0b00000000, 0b00000000 }; // <--
// Save drawing positions for each normal size segment (Top-Left anchor & 1ST DIGIT) { x0, y0, x1, y1, x2, ...}
const uint8_t drawPosNSegments[14] { 103, 15,     96, 16,     115, 16,     97, 35,     93, 38,     112, 38,     97, 55 }; // For the 2nd digit, subtract 28 from the X position
// 7-Segment style digit Reference, this time - SMALL SIZE - (Same thing as before but this time for the smol lil 3rd digit :3)
const uint8_t segRefS1_1[8] = { 0b01111100, 0b01111100, 0b01111100, 0b11111100, 0b11111000, 0b11111000, 0b11111000, 0b11110000 }; // LCD Segment ID:
const uint8_t segRefS1_2[8] = { 0b11100000, 0b11000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 }; //  --  <- 0
const uint8_t segRefS2_1[8] = { 0b00111110, 0b00111110, 0b00111110, 0b01111110, 0b01111100, 0b01111100, 0b01111100, 0b11111100 }; // [  ] <- 1, 2
const uint8_t segRefS2_2[8] = { 0b01111100, 0b00111000, 0b00010000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 }; //  --  <- 3
const uint8_t segRefS4_2[8] = { 0b11110000, 0b01110000, 0b00100000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 }; // [  ] <- 4, 5
const uint8_t segRefS5_1[8] = { 0b00111110, 0b00111110, 0b00111110, 0b01111110, 0b01111100, 0b01111100, 0b01111100, 0b11111000 }; //  --  <- 6                          0 234 6
const uint8_t segRefS5_2[8] = { 0b01111000, 0b01110000, 0b00100000, 0b00000000, 0b00000000, 0b00000000, 0b00000000, 0b00000000 }; // Each being a bit in a set value: 0b1011101
// Save drawing positions for each SMALL size segment (Same as before just look up ^^)
const uint8_t drawPosSSegments[14] { 47, 19,     40, 20,     59, 20,     41, 37,     37, 40,     56, 40,     41, 55 };
// References to the byte values to show numbers using the Draw7segDigit void { nr. 0, nr. 1, nr. 2, nr. 3, ...  LAST: empty}
const uint8_t segmentNumberReferences[10] { 0b1110111, 0b0010010, 0b1011101, 0b1011011, 0b0111010, 0b1101011, 0b1101111, 0b1010010, 0b1111111, 0b1111011 };
const uint8_t emptyNumberSegment = 0b0000000;
// References to the 3x4 digits used to show the amount of xp left till the next level (Each row is 3 pixels, they are placed one after another in 12 bits { 0, 1, 2, 3 ... })
const uint16_t expNumberReferences[10] { 0b010101101010, 0b010110010111, 0b110001010111, 0b111010001110, 0b010100111010, 
0b111100011110, 0b011100111110, 0b111001010010, 0b110111101011, 0b011111001110 };

// 128x64 Dot Matrix (Above all else)
#if DISPLAY_SPI_MODE
U8G2_ST7920_128X64_F_SW_SPI u8g2((FLIPPED_DISPLAY ? U8G2_R2 : U8G2_R0), DISPLAY_SCLK, DISPLAY_SD, DISPLAY_CS, U8X8_PIN_NONE);
#else
U8G2_ST7920_128X64_8080_F u8g2((FLIPPED_DISPLAY ? U8G2_R2 : U8G2_R0), UNIV_D0, UNIV_D1, UNIV_D2, UNIV_D3, UNIV_D4, UNIV_D5, UNIV_D6, UNIV_D7, DISPLAY_EN, DISPLAY_CD, UNIV_RS, U8X8_PIN_NONE);
#endif

// 16x2 LCD (1st in order)
#if LCD_1_I2C_MODE
  LiquidCrystal_I2C lcd1(LCD_1_ADRESS, ESP_SDA, ESP_SCL);
#else
  #if LCD_1_FOUR_PIN_MODE
  LiquidCrystal lcd1(UNIV_RS, LCD_1_E, UNIV_D4, UNIV_D5, UNIV_D6, UNIV_D7);
  #else
  LiquidCrystal lcd1(UNIV_RS, LCD_1_E, UNIV_D0, UNIV_D1, UNIV_D2, UNIV_D3, UNIV_D4, UNIV_D5, UNIV_D6, UNIV_D7);
  #endif
#endif

// 16x2 LCD (2nd in order)
#if LCD_2_I2C_MODE
  LiquidCrystal_I2C lcd2(LCD_2_ADRESS, ESP_SDA, ESP_SCL);
#else
  #if LCD_2_FOUR_PIN_MODE
  LiquidCrystal lcd2(UNIV_RS, LCD_2_E, UNIV_D4, UNIV_D5, UNIV_D6, UNIV_D7);
  #else
  LiquidCrystal lcd2(UNIV_RS, LCD_2_E, UNIV_D0, UNIV_D1, UNIV_D2, UNIV_D3, UNIV_D4, UNIV_D5, UNIV_D6, UNIV_D7);
  #endif
#endif

// 16x4 LCD (3rd in order)
#if LCD_3_I2C_MODE
  LiquidCrystal_I2C lcd3(LCD_3_ADRESS, ESP_SDA, ESP_SCL);
#else
  #if LCD_3_FOUR_PIN_MODE
  LiquidCrystal lcd3(UNIV_RS, LCD_3_E, UNIV_D4, UNIV_D5, UNIV_D6, UNIV_D7);
  #else
  LiquidCrystal lcd3(UNIV_RS, LCD_3_E, UNIV_D0, UNIV_D1, UNIV_D2, UNIV_D3, UNIV_D4, UNIV_D5, UNIV_D6, UNIV_D7);
  #endif
#endif

// 16x2 I2C LCD (4th in order)
#if LCD_4_I2C_MODE
  LiquidCrystal_I2C lcd4(LCD_4_ADRESS, ESP_SDA, ESP_SCL);
#else
  #if LCD_4_FOUR_PIN_MODE
  LiquidCrystal lcd4(UNIV_RS, LCD_4_E, UNIV_D4, UNIV_D5, UNIV_D6, UNIV_D7);
  #else
  LiquidCrystal lcd4(UNIV_RS, LCD_4_E, UNIV_D0, UNIV_D1, UNIV_D2, UNIV_D3, UNIV_D4, UNIV_D5, UNIV_D6, UNIV_D7);
  #endif
#endif

// Predefined function arguments
void Draw7segDigit(uint8_t digit = 0, uint8_t segments = 0b0001000, bool updateBuffer = false);
void DrawLevelDigits(uint16_t lvNumber = 1, bool refreshU8G2 = false);
void UpdateTimerProgressbar(uint8_t timerProgress = 95);
void UpdateDisplay3(uint8_t potValue = 0);
void UpdateScrollingLinesYoutubeStatus(uint8_t potValue = 0);
void ReturnDataUSBSerial(USBOutputFormat format = WithIndications);

void setup() {
  Serial.begin(115200);
  serialMouse.begin(115200, SERIAL_8N1, MOUSE_SERIAL_RX, MOUSE_SERIAL_TX);
  serialKeyboard.begin(115200, SERIAL_8N1, KEYBOARD_SERIAL_RX, KEYBOARD_SERIAL_TX);

  LCDDisplaysSetup();

  Wire.begin(ESP_SDA, ESP_SCL);
  Wire.setClock(I2C_WIRE_SPEED);

  ButtonsSetup();

  RedefineCustomCharactersDisplay3();
  RedefineCustomCharactersDisplay4();

  prefs.begin("M", false);
  GetLastSave_Load();

  initialScreenTest(3000);

  // First update
  lcd1.setCursor(0, 0);
  lcd1.print("Keys:           ");
  lcd1.setCursor(0, 1);
  lcd1.print("Clicks:         ");

  lcd4.setCursor(0, 1);
  lcd4.print("LOAD - Slot     ");
  lcd4.setCursor(12, 1);
  char buf[4]; itoa(savePos, buf, 10);
  lcd4.print(buf);

  CalculateLevelProgress();
  DrawLevelGraphic();

  UpdateMouseCount();
  UpdateKeyCount();
  UpdateTimeCounters();
  UpdateDisplay3();

  WiFi.begin(WIFI_SSID, WIFI_PASSWORD);
  WiFi_on = true;
}

// Set up the 4 LCDs & the 128x64 Dot matrix based on pre-compiler settings
void LCDDisplaysSetup() {

#if LCD_1_I2C_MODE
  lcd1.init(); lcd1.backlight();
#else
  lcd1.begin(16, 2);
#endif

#if LCD_2_I2C_MODE
  lcd2.init(); lcd2.backlight();
#else
  lcd2.begin(16, 2);
#endif

#if LCD_3_I2C_MODE
  lcd3.init(); lcd3.backlight();
#else
  lcd3.begin(16, 4);
#endif

#if LCD_4_I2C_MODE
  lcd4.init(); lcd4.backlight();
#else
  lcd4.begin(16, 2);
#endif

  u8g2.begin();
}

void ButtonsSetup() {

#if USES_PCF_EXPANDER
  pcf.begin(PCF_I2C_ADRESS, &Wire);
  pcf.digitalWrite(BUTTON1_PCF_PIN, HIGH);
  pcf.digitalWrite(BUTTON2_PCF_PIN, HIGH);
  pcf.digitalWrite(BUTTON3_PCF_PIN, HIGH);
#else
  pinMode(BUTTON1_PIN, INPUT_PULLUP);
  pinMode(BUTTON2_PIN, INPUT_PULLUP);
  pinMode(BUTTON3_PIN, INPUT_PULLUP);
#endif
}

// Fills & tests displays with filler screen content (Display 1, Display 2 - on the LCDs and the screen test)
void initialScreenTest(uint32_t screenTime) {
  // Display 1 - [16x2 LCD]
  lcd1.setCursor(0, 0);
  lcd1.print("Display 1");
  delay(1);
  lcd1.setCursor(0, 1);
  lcd1.print(LCD_1_I2C_MODE ? "[16x2 LCD I2C]" : "[16x2 LCD]");

  // Display 2 - [16x2 LCD]
  lcd2.setCursor(0, 0);
  lcd2.print("Display 2");
  delay(1);
  lcd2.setCursor(0, 1);
  lcd2.print(LCD_2_I2C_MODE ? "[16x2 LCD I2C]" : "[16x2 LCD]");

  // Display 3 - [16x4 LCD]
  lcd3.setCursor(0, 1);
  lcd3.print("Display 3");
  delay(1);
  lcd3.setCursor(0, 2);
  lcd3.print(LCD_3_I2C_MODE ? "[16x4 LCD I2C]" : "[16x4 LCD]");

  // Display 4 - [16x2 LCD]
  lcd4.setCursor(0, 0);
  lcd4.print("Display 4");
  delay(1);
  lcd4.setCursor(0, 1);
  lcd4.print(LCD_4_I2C_MODE ? "[16x2 LCD I2C]" : "[16x2 LCD]");

  // Display 5 - 128x64 Matrix
  u8g2.clearBuffer();
  
  for(int i = 0; i < 32; i++) { 
    uint8_t i_div_2 = i / 2;
    u8g2.drawPixel(i_div_2, i);
    u8g2.drawPixel(i_div_2, 63 - i);
  } for(int i = 96; i < 128; i++) { 
    uint8_t i_div_2 = (i / 2) + 64;
    u8g2.drawPixel(i_div_2, 127 - i);
    u8g2.drawPixel(i_div_2, -64 + i);
  } u8g2.setFont(u8g2_font_6x10_tf);
  u8g2.drawStr(38, 10, "Display 5");
  u8g2.drawStr(25, 20, "128x64 Matrix");
  u8g2.drawStr(22, 63, "v1.0 - 09/2026");
  u8g2.setFont(u8g2_font_10x20_tf);
  u8g2.drawStr(29, 48, "mpws7_7");
  u8g2.sendBuffer();
  
  delay(screenTime);
}

void processMouse() {
    while (serialMouse.available() > 0) {
        uint8_t packet = serialMouse.read();
        // Ignore anything that isn't a mouse packet
        if (packet != PACKET_MOUSE) continue;

        bool hasData = false;
        for(int r = 0; r < 10000; r++) { // Max wait: 100ms
          if(serialMouse.available() < 4) { delayMicroseconds(10); }
          else { hasData = true; break; }
        }

        if(!hasData) return;

        // Check each button state
        uint8_t mouseButtons = serialMouse.read();

        int8_t x = (int8_t)serialMouse.read();
        int8_t y = (int8_t)serialMouse.read();
        int8_t wheel = (int8_t)serialMouse.read();

        bool queToUpdate = false;
        if(mouseButtons != lastMouseButtons) {
          for(int b = 0; b < 8; b++) {
            uint8_t bitCheck = 1 << b;
            if(lastMouseButtons & bitCheck && !(mouseButtons & bitCheck)) { MousePress(); queToUpdate = true; }
          } // On any button press mouseCount is incremented
        } lastMouseButtons = mouseButtons;
        if(queToUpdate) { 
          if(currentContent1 == Keys_Clicks) { UpdateMouseCount(); }
          else { UpdateTotalSession(); } 
        }
    }
}

void processKeyboard() {
    while (serialKeyboard.available() > 0) {
        uint8_t packet = serialKeyboard.read();
        // Ignore antything that isn't keyboard
        if (packet != PACKET_KEYBOARD) continue;

        bool hasData = false;
        for(int r = 0; r < 10000; r++) { // Max wait: 100ms
          if(serialKeyboard.available() < 2) { delayMicroseconds(10); }
          else { hasData = true; break; }
        }

        if(!hasData) return;

        uint8_t pressed = serialKeyboard.read();
        uint8_t keycode = serialKeyboard.read();

        if (pressed) { KeyPress(); }
        // On any key press keyCount is incremented
    }
}

void KeyPress() {
  keyCount++; keyCounter++; sessionTotal++;
  if(currentContent1 == Keys_Clicks) { UpdateKeyCount(); }
  else { UpdateTotalSession(); }
  xp += 7;
  keyPerSecondCount++;
  if(xp >= needExp) { LevelUp(true); }
}

void MousePress() {
  mouseCount++; keyCounter++; sessionTotal++;
  xp += 8;
  mousePerSecondCount++;
  if(xp >= needExp) { LevelUp(true); }
}

void UpdateMouseCount() {
  uint8_t digitCount = getDigitCount(mouseCount);
  char buf[digitCount + 1];
  itoa(mouseCount, buf, 10);
  lcd1.setCursor(16 - digitCount, 1);
  lcd1.print(buf);
}

void UpdateKeyCount() {
  uint8_t digitCount = getDigitCount(keyCount);
  char buf[digitCount + 1];
  itoa(keyCount, buf, 10);
  lcd1.setCursor(16 - digitCount, 0);
  lcd1.print(buf);
}

void UpdateTotalSession() {
  uint64_t totalCount = keyCount + mouseCount;

  uint8_t digitCount_total = getDigitCount(totalCount);
  char buf[digitCount_total + 1];
  itoa(totalCount, buf, 10);

  uint8_t digitCount_session = getDigitCount(sessionTotal);
  char buf2[digitCount_session + 1];
  itoa(sessionTotal, buf2, 10);

  lcd1.setCursor(16 - digitCount_total, 0);
  lcd1.print(buf);

  lcd1.setCursor(16 - digitCount_session, 1);
  lcd1.print(buf2);
}

void RedrawDisplay1() {
    if(currentContent1 == Total_Session) {
    lcd1.setCursor(0, 0);
    lcd1.print("Total:          ");
    lcd1.setCursor(0, 1);
    lcd1.print("Session:        ");
    UpdateTotalSession();
  } else if(currentContent1 == Keys_Clicks) {
    lcd1.setCursor(0, 0);
    lcd1.print("Keys:           ");
    lcd1.setCursor(0, 1);
    lcd1.print("Clicks:         ");
    UpdateKeyCount();
    UpdateMouseCount();
  }
}

void ChangeDisplay1Content() {
  if(currentContent1 == Keys_Clicks) {
    currentContent1 = Total_Session;
  } else {
    currentContent1 = Keys_Clicks;
  }
  RedrawDisplay1();
}

void UpdateTimeCounters() {
  double totalHours = (double)totalTime / 3600;
  totalHours = (totalHours * 10.0) / 10.0;
  uint32_t sessionTime = millis() / 1000;
  // Gets the amount of space neccesary for the buffer based on session time
  uint8_t charBufferSize = getDigitCount_h_mm_ss(sessionTime);
  char bufSession[charBufferSize];
  uint32_t seconds = sessionTime % 60;
  uint32_t minutes = (sessionTime / 60) % 60;
  uint32_t hours = sessionTime / 3600;
  sprintf(bufSession, "%d:%02d:%02d", hours, minutes, seconds);
  // Gets the amount of space neccesary for the buffer based on total time
  uint8_t charBuffer2Size = getDigitCount_h_count(totalHours);
  char bufTotal[charBuffer2Size];
  sprintf(bufTotal, "%.1fh", totalHours);
  // Printing values
  lcd2.setCursor(0, 0);
  lcd2.print((charBuffer2Size > 10) ? "Tot:" : "Total:      ");
  lcd2.setCursor(17 - charBuffer2Size, 0);
  lcd2.print(bufTotal);
  lcd2.setCursor(0, 1);
  lcd2.print((charBuffer2Size > 8) ? "Time:" : "Up-Time: ");
  lcd2.setCursor(17 - charBufferSize, 1);
  lcd2.print(bufSession);
}

void UpdatePotPosition() {
  potValue = analogRead(POTENTIOMETER_PIN);
  potValueDivided = (potValue / (4095 / (Display3_totalLines - 4)));
  if(potValueDivided != lastPotPosition) {
  if(currentContent3 == YoutubeStatusMenu) { UpdateDisplay3(potValueDivided); }
  lastPotPosition = potValueDivided; }
}

void UpdateDisplay3(uint8_t potValue) {
  if(currentContent3 == ConnectingWiFi || currentContent3 == GettingAnalytics) { ConnectingWiFiScreen(); }
  else if (currentContent3 == Failed) { PrintFailMessage(); }
  else if(currentContent3 == YoutubeStatusMenu) { UpdateYoutubeStatus(potValue); }
}

void ConnectingWiFiScreen() {
  lcd3.clear();
  if(currentContent3 == ConnectingWiFi || currentContent3 == GettingAnalytics) {
    switch(currentContent3) {
      case ConnectingWiFi: lcd3.setCursor(3, 1); lcd3.print("Connecting"); break;
      case GettingAnalytics: lcd3.setCursor(2, 1); lcd3.print("Getting Data"); break;
    }
    WiFiDotAnimationFrame = (WiFiDotAnimationFrame + 1) % 8;
    lcd3.setCursor(6, 2);
    for(int i = 0; i < 4; i++) {
      uint8_t dotFrame = WiFiDotAnimationFrame + i;
      char selectedDotChar;
      switch(dotFrame) {
        case 0: case 1: case 8: case 9: selectedDotChar = 0x00; break;
        case 2: case 7: case 10: selectedDotChar = 0x06; break;
        case 3: case 6: selectedDotChar = 0x01; break;
        case 4: case 5: selectedDotChar = 0x07; break;
      } lcd3.write(selectedDotChar);
    }
  }
}

void PrintFailMessage() {
  if(WiFi_on) { WiFi.disconnect(); WiFi.mode(WIFI_OFF); WiFi_on = false; }
  else { return; }
  lcd3.clear();
  lcd3.setCursor(0, 0);
  lcd3.print("CONNECTION FAIL:");
  for(int l = 0; l < 3; l++) {
    lcd3.setCursor(0, l + 1);
    for(int c = 0; c < 16; c++) {
      char character = errorMessage[c + (l * 16)];
      if(character == '\0') { return; }
      lcd3.write(character);
    }
  }
}

void UpdateYoutubeStatus(uint8_t potValue) {
  lcd3.clear();
  // Starting line of data that's printed on the screen
  int lineIndex = 0;
  for(int i = potValue; i < (potValue + 4); i++) {
    if(lineCharCount[i] > 16) {
      // Scrolling line
      char display_buf[17];
      for(int c = 0; c < 16; c++) {
        display_buf[c] = YoutubeStatus[i][c + lineScrollPosition[i]];
      } display_buf[16] = '\0';
      lcd3.setCursor(0, lineIndex);
      lcd3.print(display_buf);
    } else {
      // Static Line
      lcd3.setCursor(0, lineIndex);
      lcd3.print(YoutubeStatus[i]);
    } lineIndex++;
  }
}

void UpdateScrollingLinesYoutubeStatus(uint8_t potValue) {
  bool queToUpdate = false;
  for(int i = potValue; i < (potValue + 4); i++) {
    if(lineCharCount[i] > 16) {
      lineScrollPosition[i] += (lineScrollDirection[i] ? 1 : -1);
      if(lineScrollPosition[i] <= 0) { lineScrollDirection[i] = true; lineScrollPosition[i] = 0; }
      if(lineScrollPosition[i] >= lineCharCount[i] - 16) { lineScrollDirection[i] = false; lineScrollPosition[i] = lineCharCount[i] - 16; }
      queToUpdate = true;
    }
  }
  if(queToUpdate) { UpdateDisplay3(potValue); }
}

void UpdateDisplay4() {
  if(currentContent4 == KeyPerSecond) { UpdateKPS(); } 
  else if(currentContent4 == OnlyKey || currentContent4 == OnlyMouse) { UpdateKPS_Specific(); }
  else if(currentContent4 == SaveDataManage || currentContent4 == SaveDataManage2) { UpdateSaveDataManager(); }
  else if(currentContent4 == Timer || currentContent4 == Stopwatch) { UpdateTimerStopwatch(); }
  else if(currentContent4 == SetTimer) { TimerSettingUpdate(); }
}

void ChangeDisplay4Content_Button2() {
  // Clear custom characters from stopwatch
  bool clearCustomCharacters = false;
  if(currentContent4 == Stopwatch) { clearCustomCharacters = true; }

  if(currentContent4 == KeyPerSecond || currentContent4 == OnlyKey || currentContent4 == OnlyMouse) {
    currentContent4 = Timer; UpdateTimerProgressbar();
  } else if(currentContent4 == Timer || currentContent4 == Stopwatch) {
    currentContent4 = SaveDataManage; RedrawSaveTimer();
  } else if(currentContent4 == SetTimer) {
    AdvanceTimerSetting();
  } else {
    currentContent4 = KeyPerSecond;
  } 

  if(clearCustomCharacters) { RedefineCustomCharactersDisplay4(); }

  UpdateDisplay4();
}

void ChangeDisplay4Content_Button3() {
  // For Keys/Second
  if(currentContent4 == KeyPerSecond) {
      currentContent4 = OnlyKey;
  } else if(currentContent4 == OnlyKey) {
    currentContent4 = OnlyMouse;
  } else if(currentContent4 == OnlyMouse) {
    currentContent4 = KeyPerSecond;
  }
  // For Save Data
  if(currentContent4 == SaveDataManage) {
      currentContent4 = SaveDataManage2; RedrawSaveTimer();
  } else if(currentContent4 == SaveDataManage2) {
    currentContent4 = SaveDataManage; RedrawSaveTimer();
  } 
  // Timer
  if(currentContent4 == Timer) {
    if(timerTime > 0) { timerRunning = !timerRunning; }
    else { 
      if(!timerFlickerState) { lcd4.backlight(); timerFlickerState = false; } // Turn backlight on if left off
      timerTime = timerStartTime; timerRunning = false; 
    }
  } else if(currentContent4 == Stopwatch) {
    stopwatchRunning = !stopwatchRunning;
  }

  UpdateDisplay4();
}

// Displays KPS and MPS on 2 rows (Update rate: 1hz)
void UpdateKPS() {
  lcd4.setCursor(0, 0); lcd4.print(" Keys");
  for(int k = 0; k < 7; k++) { // Histograph for KPS
    uint8_t historyIndex = 5 + k; char bePrinted;
    switch(kpsHistory[historyIndex]) {
      case 0: bePrinted = ' '; break;
      case 1: case 2: bePrinted = (char)0x05; break;
      case 3: case 4: bePrinted = (char)0x06; break;
      case 5: case 6: bePrinted = (char)0x07; break;
      default: bePrinted = (char)0xFF;
    } lcd4.write(bePrinted);
  } 
  if(keysPerSecond < 10) lcd4.write(' ');
  char kps_buff[5];
  sprintf(kps_buff, "%d/s", keysPerSecond);
  lcd4.print(kps_buff);

  lcd4.setCursor(0, 1); lcd4.print("Mouse");
  for(int m = 0; m < 7; m++) { // Histograph for MPS
    uint8_t historyIndex = 5 + m; char bePrinted;
    switch(mpsHistory[historyIndex]) {
      case 0: bePrinted = ' '; break;
      case 1: case 2: bePrinted = (char)0x05; break;
      case 3: case 4: bePrinted = (char)0x06; break;
      case 5: case 6: bePrinted = (char)0x07; break;
      default: bePrinted = (char)0xFF;
    } lcd4.write(bePrinted);
  }
  if(mousePerSecond < 10) lcd4.write(' ');
  char mps_buff[5];
  sprintf(mps_buff, "%d/s", mousePerSecond);
  lcd4.print(mps_buff);
}

// Displays either only KPS or MPS on 2 rows (Update rate: 2hz)
void UpdateKPS_Specific() {
  // Selects keyboard or mouse values based on currentContent4
  bool isMouse = (currentContent4 == OnlyMouse);
  uint8_t history[12];
  if(isMouse) { memcpy(history, mpsHistory, 12); }
  else { memcpy(history, kpsHistory, 12); }
  uint8_t perSecondValue = (isMouse ? mousePerSecond : keysPerSecond);

  lcd4.setCursor(0, 0);
  lcd4.print(isMouse ? "CL" : "KE");
  for(int k = 0; k < 12; k++) { // Histograph for selected value
    char bePrinted;
    switch(history[k]) {
      case 0: case 1: case 2: case 3: case 4: bePrinted = ' '; break;
      case 5: bePrinted = (char)0x05; break;
      case 6: bePrinted = (char)0x06; break;
      case 7: bePrinted = (char)0x07; break;
      default: bePrinted = (char)0xFF;
    } lcd4.write(bePrinted);
  } 
  if(perSecondValue < 10) lcd4.write(' ');
  char buff[3];
  itoa(perSecondValue, buff, 10);
  lcd4.print(buff);

  lcd4.setCursor(0, 1); 
  lcd4.print(isMouse ? "IK" : "YS");
  for(int k = 0; k < 12; k++) { // Histograph for selected value
    char bePrinted;
    switch(history[k]) {
      case 0: bePrinted = ' '; break;
      case 1: bePrinted = (char)0x05; break;
      case 2: bePrinted = (char)0x06; break;
      case 3: bePrinted = (char)0x07; break;
      default: bePrinted = (char)0xFF;
    } lcd4.write(bePrinted);
  }
  lcd4.print("/s");
}

// Shows save data status and updates
void UpdateSaveDataManager() {
  if(currentContent4 == SaveDataManage) {

    lcd4.setCursor(0, 0);
    lcd4.print("Saves:          ");
    uint8_t digitCount = getDigitCount(bestOrderIndex);
    char buf[digitCount + 1];
    itoa(bestOrderIndex, buf, 10);
    lcd4.setCursor(16 - digitCount, 0);
    lcd4.print(buf);

    if(saveTimer != 255) return; // Skip 2nd line if SAVE... text is on screen

    uint32_t left; // Saves left assuming NVS has a lifespan of 10000 saves in each slot
    uint32_t maxPositions = (uint16_t)MAX_SAVE_POSITIONS_NVS * 10000;
    if(bestOrderIndex > maxPositions) { left = 0; }
    else { left = maxPositions - bestOrderIndex; }
    lcd4.setCursor(0, 1);
    lcd4.print("Left:           ");
    uint8_t digitCount2 = getDigitCount(left);
    char buf2[digitCount2 + 1];
    itoa(left, buf2, 10);
    lcd4.setCursor(16 - digitCount2, 1);
    lcd4.print(buf2);

  } else if(currentContent4 == SaveDataManage2) {

    double lifespan;
    uint32_t maxPositions = (uint16_t)MAX_SAVE_POSITIONS_NVS * 10000;
    if(bestOrderIndex > maxPositions) { lifespan = 0; }
    else { lifespan = 100.0 - (((double)bestOrderIndex / maxPositions) * 100.0); }
    lcd4.setCursor(0, 0);
    lcd4.print("Lifespan:       ");
    uint8_t digitCount = getDigitCount((uint8_t)lifespan);
    char buf[digitCount + 4];
    lifespan = floor(lifespan * 100.0) / 100.0; // Trunctuate 2nd decimal for sprintf
    sprintf(buf, "%.2f", lifespan);
    lcd4.setCursor(12 - digitCount, 0);
    lcd4.print(buf);
    lcd4.write('%');

    if(saveTimer != 255) return;

    uint16_t timeleft;
    if(idleTimer <= 300) { timeleft = 300 - idleTimer; }
    else { timeleft = 1800 - idleTimer; }
    uint8_t keysleft;
    if(keyCounter > 200) { keysleft = 0; }
    else { keysleft = 200 - keyCounter; }
    lcd4.setCursor(0, 1); lcd4.print("SAVING ");
    uint8_t minutes = timeleft / 60;
    uint8_t seconds = timeleft % 60;
    char buf_time[6];
    sprintf(buf_time, "%02d:%02d", minutes, seconds);
    lcd4.setCursor(7, 1);
    lcd4.print(buf_time); lcd4.write('|');
    uint8_t digitsLeft = getDigitCount(keysleft);
    char buf_left[digitsLeft + 1];
    itoa(keysleft, buf_left, 10);
    lcd4.setCursor(13, 1);
    if(keysleft < 100) lcd4.write(' ');
    if(keysleft < 10) lcd4.write(' ');
    lcd4.print(buf_left);
  }
}

void UpdateTimerStopwatch() {
  if(currentContent4 == Timer) {
    lcd4.setCursor(0, 0);
    lcd4.print("TIMER |  ");
    if(timerTime >= 0) {
      uint8_t hours = (timerTime / 3600);
      uint8_t minutes = (timerTime / 60) % 60;
      uint8_t seconds = timerTime % 60;
      uint8_t digitCount = getDigitCount_h_mm_ss(timerTime);
      char buf[digitCount];
      sprintf(buf, "%d:%02d:%02d", hours, minutes, seconds);
      lcd4.setCursor(17 - digitCount, 0);
      lcd4.print(buf);
      uint8_t timerProgress96 = (uint8_t)(((double)timerTime / timerStartTime) * 96.0); // 0 to 95 (6 for each character * 16 characters)
      if(timerProgress96 != lastTimerProgress96) { UpdateTimerProgressbar(timerProgress96); }
      lastTimerProgress96 = timerProgress96;
    } else {
      lcd4.setCursor(9, 0);
      lcd4.print("0:00:00");
    }
  } else if(currentContent4 == Stopwatch) {
    lcd4.setCursor(0, 0);
    lcd4.print("STOPWATCH  | ");
    uint16_t hours = (stopwatchTime / 3600);
    uint8_t minutes = (stopwatchTime / 60) % 60;
    uint8_t seconds = stopwatchTime % 60;
    uint8_t digitCount = getDigitCount_h_mm_ss(stopwatchTime);
    char buf[digitCount + 4];
    sprintf(buf, "%d:%02d:%02d  | ", hours, minutes, seconds);
    lcd4.setCursor(0, 1);
    if(hours < 100) lcd4.write(' ');
    if(hours < 10) lcd4.write(' ');
    lcd4.print(buf);
    UpdateStopwatchCircle();
  }
}

void FlickerDisplay4() {
  timerFlickerState = !timerFlickerState;
#if LCD_4_I2C_MODE // Flicker screen backlight 
  if(timerFlickerState) { lcd4.backlight(); }
  else { lcd4.noBacklight(); }
#else // Flicker screen contents
  if(timerFlickerState) { lcd4.clear(); }
#endif
}

// Timer Progressbar printing
void UpdateTimerProgressbar(uint8_t timerProgress) {
  lcd4.setCursor(0, 1);
  for(int i = 0; i < 16; i++) {
    int8_t characterFill = timerProgress - (i * 6);

    if(characterFill < 1) { lcd4.write(' '); }
    else if(characterFill == 1) { lcd4.write((char)0x00); }
    else if(characterFill == 2) { lcd4.write((char)0x01); }
    else if(characterFill == 3) { lcd4.write((char)0x02); }
    else if(characterFill == 4) { lcd4.write((char)0x03); }
    else { lcd4.write((char)0x04); }
  }
}

void UpdateStopwatchCircle() {
  stopwatchFlickerState = !stopwatchFlickerState;
  uint8_t secondCount = stopwatchTime % 60;
  for(int i = 0; i < 6; i++) {
    char selectedSegment;
    switch(i) {
      case 0: lcd4.setCursor(14, 0); selectedSegment = 0x01; break;
      case 1: lcd4.setCursor(15, 0); selectedSegment = 0x02; break;
      case 2: lcd4.setCursor(15, 1); selectedSegment = 0x05; break;
      case 3: lcd4.setCursor(14, 1); selectedSegment = 0x04; break;
      case 4: lcd4.setCursor(13, 1); selectedSegment = 0x03; break;
      case 5: lcd4.setCursor(13, 0); selectedSegment = 0x00; break;
    }
    bool normalCondition = (secondCount - (i * 10) > 10);
    bool flickerCondition = (secondCount - (i * 10) > 0 && stopwatchFlickerState);
    if(normalCondition || flickerCondition) { lcd4.write(selectedSegment); }
    else { lcd4.write(' '); }
  }
}

void InitTimerSetting() {
  currentContent4 = SetTimer; 

  lcd4.setCursor(0, 0);
  lcd4.print(" SET  |         ");
  lcd4.setCursor(0, 1);
  lcd4.print("TIMER | ");
  setHours = timerStartTime / 3600;
  setMinutes = (timerStartTime / 60) % 60;
  setSeconds = timerStartTime % 60;
  char buf[9];
  sprintf(buf, "%02d:%02d:%02d", setHours, setMinutes, setSeconds);
  lcd4.print(buf);

  UpdateDisplay4();
}

void ResetStopwatch() {
  stopwatchTime = 0; 
  stopwatchRunning = false;
  UpdateDisplay4();
}

void TimerSettingUpdate() {
  timerSettingFlicker = !timerSettingFlicker;
  uint8_t displayValue, displayXposition; // { Seconds ; 14 } / { Minutes ; 11 } / { Hours ; 8 }
  switch(selectedValueSetting) {
    case Seconds: displayValue = setSeconds; displayXposition = 14; break;
    case Minutes: displayValue = setMinutes; displayXposition = 11; break;
    case Hours: displayValue = setHours; displayXposition = 8; break;
  }
  lcd4.setCursor(displayXposition, 0); 
  lcd4.write((char)0x7F); lcd4.write('|'); // prints: '<- |'
  lcd4.setCursor(displayXposition, 1);
  if(timerSettingFlicker) { lcd4.print((char)0xFF); lcd4.print((char)0xFF); } // Fill characters
  else { char value_buf[3];
    sprintf(value_buf, "%02d", displayValue);
    lcd4.print(value_buf);
  }
}

void TimerSettingChange() {
  // Advance selected value
  switch(selectedValueSetting) {
    case Seconds: setSeconds = (setSeconds + 1) % 60; timerSettingFlicker = true; break;
    case Minutes: setMinutes = (setMinutes + 1) % 60; timerSettingFlicker = true; break;
    case Hours: setHours = (setHours + 1) % 99; timerSettingFlicker = true; break;
  } UpdateDisplay4();
}

void AdvanceTimerSetting() {
  // Display previous value so filler characters don't remain
  uint8_t displayValue, displayXposition;
  switch(selectedValueSetting) {
    case Seconds: displayValue = setSeconds; displayXposition = 14; break;
    case Minutes: displayValue = setMinutes; displayXposition = 11; break;
    case Hours: displayValue = setHours; displayXposition = 8; break;
  }
  lcd4.setCursor(displayXposition, 0); 
  lcd4.print("  ");
  lcd4.setCursor(displayXposition, 1);
  char value_buf[3];
  sprintf(value_buf, "%02d", displayValue);
  lcd4.print(value_buf);

  if(selectedValueSetting == Seconds) { selectedValueSetting = Minutes; }
  else if(selectedValueSetting == Minutes) { selectedValueSetting = Hours; }
  else if(selectedValueSetting == Hours) { 
  selectedValueSetting = Seconds; 
  timerStartTime = (setHours * 3600) + (setMinutes * 60) + setSeconds;
  timerTime = timerStartTime;
  currentContent4 = Timer; UpdateTimerProgressbar(); 
  }

  UpdateDisplay4();
}

void ChangeMode_TimerStopwatch() {
  if(currentContent4 == Timer) {
    currentContent4 = Stopwatch;
    RedefineCustomCharactersDisplay4();
    UpdateStopwatchCircle();
  } else if(currentContent4 == Stopwatch) {
    currentContent4 = Timer; 
    RedefineCustomCharactersDisplay4();
    UpdateTimerProgressbar(); 
  }

  UpdateDisplay4();
}

// Updates both KPS and MPS, intended to be updated 1 time / s
void KPSHistoryUpdate() {
  uint8_t kpsHistoryLength = sizeof(kpsHistory);
  uint8_t mpsHistoryLength = sizeof(mpsHistory);
  for(int k = 0; k < kpsHistoryLength; k++) {
    if(k == kpsHistoryLength - 1) { kpsHistory[k] = keyPerSecondCount; }
    else { kpsHistory[k] = kpsHistory[k + 1]; }
  } for(int m = 0; m < mpsHistoryLength; m++) {
    if(m == mpsHistoryLength - 1) { mpsHistory[m] = mousePerSecondCount; }
    else { mpsHistory[m] = mpsHistory[m + 1]; }
  } keysPerSecond = keyPerSecondCount; keyPerSecondCount = 0;
  mousePerSecond = mousePerSecondCount; mousePerSecondCount = 0;
}

// Updates ONLY KPS, intended to be updated 2 times / s
void KPSHistoryUpdate_KEY() {
  uint8_t kpsHistoryLength = sizeof(kpsHistory);
  for(int k = 0; k < kpsHistoryLength; k++) {
    if(k == kpsHistoryLength - 1) { kpsHistory[k] = keyPerSecondCount; }
    else { kpsHistory[k] = kpsHistory[k + 1]; } // History will contain KPS but divided by 2, (aka kpsDistory[4] = 3; [Actual KPS: 6])
  } keysPerSecond = keyPerSecondCount + kpsHistory[kpsHistoryLength - 2]; keyPerSecondCount = 0;
  mousePerSecondCount = 0;
}

// Updates ONLY MPS, intended to be updated 2 times / s
void KPSHistoryUpdate_MOUSE() {
  uint8_t mpsHistoryLength = sizeof(mpsHistory);
  for(int m = 0; m < mpsHistoryLength; m++) {
    if(m == mpsHistoryLength - 1) { mpsHistory[m] = mousePerSecondCount; }
    else { mpsHistory[m] = mpsHistory[m + 1]; } // History will contain MPS but divided by 2, (aka mpsDistory[1] = 5; [Actual MPS: 10])
  } mousePerSecond = mousePerSecondCount + mpsHistory[mpsHistoryLength - 2]; mousePerSecondCount = 0; 
  keyPerSecondCount = 0;
}

void Button1_Down() {
  b1hold = millis();
  b1enabled = true;
}

void Button2_Down() {
  b2hold = millis();
  b2enabled = true;
}

void Button3_Down() {
  b3hold = millis();
  b3enabled = true;

  if(currentContent4 == SetTimer) {
    TimerSettingChange();
  }
}

// Button 1 changes the content shown on Display 1
void Button1_Up() {
  ChangeDisplay1Content();
}

void Button2_Up() {
  ChangeDisplay4Content_Button2();
}

void Button3_Up() {
  ChangeDisplay4Content_Button3();
}

// Gets called 1 time after holding 1 second
void Button1_Hold() {
  ESP.restart();
}

void Button2_Hold() {
  // Timer (re)setting
  if(currentContent4 == Timer) {
    InitTimerSetting();
  } else if(currentContent4 == Stopwatch) {
    ResetStopwatch();
  } 
}

void Button3_Hold() {
  if(currentContent4 == SaveDataManage || currentContent4 == SaveDataManage2) { 
    InitSaving(); 
    RedrawSaveTimer(); 
    UpdateDisplay4();
  }

  ChangeMode_TimerStopwatch();
}

// Gets called constantly (every time loop() is called) after holding 1 second
void Button1_Holding() {
  // -
}

void Button2_Holding() {
  // -
}

void Button3_Holding() {
  if(currentContent4 == SetTimer) {
    if(millis() - holdTimer >= 100) {
      holdTimer = millis();
      TimerSettingChange();
    }
  }
}

void UpdateButtonStates() {
  bool Button1_Low, Button2_Low, Button3_Low;
#if USES_PCF_EXPANDER
  Button1_Low = (pcf.digitalRead(BUTTON1_PCF_PIN) == LOW);
  Button2_Low = (pcf.digitalRead(BUTTON2_PCF_PIN) == LOW);
  Button3_Low = (pcf.digitalRead(BUTTON3_PCF_PIN) == LOW);
#else 
  Button1_Low = (digitalRead(BUTTON1_PIN) == LOW);
  Button2_Low = (digitalRead(BUTTON2_PIN) == LOW);
  Button3_Low = (digitalRead(BUTTON3_PIN) == LOW);
#endif
  if(Button1_Low) { if(!button1) { Button1_Down(); } button1 = true; } // Button down (LOW)
  else { if(button1 && b1enabled) { Button1_Up(); } button1 = false; } // Button up (HIGH)
  if(Button2_Low) { if(!button2) { Button2_Down(); } button2 = true; } 
  else { if(button2 && b2enabled) { Button2_Up(); } button2 = false; }
  if(Button3_Low) { if(!button3) { Button3_Down(); } button3 = true; } 
  else { if(button3 && b3enabled) { Button3_Up(); } button3 = false; }
}

void RedefineCustomCharactersDisplay3() {
  lcd3.createChar(0, smallWiFiDot); delay(1);
  lcd3.createChar(1, rombusStar); delay(1);
  lcd3.createChar(2, upArrow); delay(1);
  lcd3.createChar(3, viewIcon); delay(1);
  lcd3.createChar(4, likeIcon); delay(1);
  lcd3.createChar(5, commentIcon); delay(1);
  lcd3.createChar(6, mediumWiFiDot); delay(1);
  lcd3.createChar(7, largeWiFiDot); delay(1);
}

void RedefineCustomCharactersDisplay4() {
  if(currentContent4 == Stopwatch) {
    lcd4.createChar(0, timerCircle1); delay(1);
    lcd4.createChar(1, timerCircle2); delay(1);
    lcd4.createChar(2, timerCircle3); delay(1);
    lcd4.createChar(3, timerCircle4); delay(1);
    lcd4.createChar(4, timerCircle5); delay(1);
    lcd4.createChar(5, timerCircle6); delay(1);
  } else {
    lcd4.createChar(0, charFill1); delay(1);
    lcd4.createChar(1, charFill2); delay(1);
    lcd4.createChar(2, charFill3); delay(1);
    lcd4.createChar(3, charFill4); delay(1);
    lcd4.createChar(4, charFill5); delay(1);
    lcd4.createChar(5, charVertical1); delay(1);
    lcd4.createChar(6, charVertical2); delay(1);
    lcd4.createChar(7, charVertical3); delay(1);
  }
}

// Manages the ButtonX_Hold() and ButtonX_Holding() functions
void CheckHoldTime() {
  if(button1 && (millis() - b1hold >= 1000)) { 
  if(b1enabled) { Button1_Hold(); b1enabled = false; } // Calls once
  Button1_Holding(); } // Calls constantly (acts as loop())

  if(button2 && (millis() - b2hold >= 1000)) { 
  if(b2enabled) { Button2_Hold(); b2enabled = false; }
  Button2_Holding(); }

  if(button3 && (millis() - b3hold >= 1000)) { 
  if(b3enabled) { Button3_Hold(); b3enabled = false; } 
  Button3_Holding(); }
}

uint8_t getDigitCount(uint64_t num) {
  if(num < 10) return 1;
  if(num < 100) return 2;
  if(num < 1000) return 3;
  if(num < 10000) return 4;
  if(num < 100000) return 5;
  if(num < 1000000) return 6;
  if(num < 10000000) return 7;
  if(num < 100000000) return 8;
  if(num < 1000000000) return 9;
  if(num < 10000000000) return 10;
  if(num < 100000000000) return 11;
  if(num < 1000000000000) return 12;
  if(num < 10000000000000) return 13;
  if(num < 100000000000000) return 14;
  if(num < 1000000000000000) return 15;
  return 16;
}

// Returns length + 1 to comensate for '/0'
uint8_t getDigitCount_h_mm_ss(uint32_t time) {
  if(time < 36000) return 8;
  if(time < 360000) return 9;
  if(time < 3600000) return 10;
  if(time < 36000000) return 11;
  return 12;
}

// Returns length + 1 to comensate for '/0'
uint8_t getDigitCount_h_count(double time) {
  if(time < 10) return 5;
  if(time < 100) return 6;
  if(time < 1000) return 7;
  if(time < 10000) return 8;
  if(time < 100000) return 9;
  if(time < 1000000) return 10;
  if(time < 10000000) return 11;
  return 12;
}

void CalculateLevelProgress() {
  xp = (keyCount * 7) + (mouseCount * 8) + (totalTime / 2);
  while(xp >= needExp) {
    LevelUp(false);
  }
}

void LevelUp(bool showLvUp) {
  xp -= needExp; level++;
  needExp = ((level * level) * 1240) + 13760;
  if(showLvUp) DrawLvUpScreen();
}

void DrawLevelGraphic() {
  u8g2.clearDisplay();
  u8g2.clearBuffer();
  // Update buffer for all avaliable zones (horizontal: i % 16 | vertical: i / 16)
  for(int i = 0; i < 114; i++) { // 114 instead of (16 * 8) as we're skipping the last 14 (empty)
    uint8_t buffer[8];
    switch(i) { // Get buffer based on i
      case 0: memcpy(buffer, backRef00_0, 8); break;
      case 5: memcpy(buffer, backRef05_0, 8); break;
      case 6: memcpy(buffer, backRef06_0, 8); break;
      case 7: memcpy(buffer, backRef07_0, 8); break;
      case 8: case 9: case 10: case 11: case 12: case 13: case 14: memcpy(buffer, backRef08_0, 8); break;
      case 15: memcpy(buffer, backRef15_0, 8); break;
      case 16: memcpy(buffer, backRef00_1, 8); break;
      case 17: memcpy(buffer, backRef01_1, 8); break;
      case 18: memcpy(buffer, backRef02_1, 8); break;
      case 19: memcpy(buffer, backRef03_1, 8); break;
      case 20: memcpy(buffer, backRef04_1, 8); break;
      case 21: memcpy(buffer, backRef05_1, 8); break;
      case 22: memcpy(buffer, backRef06_1, 8); break;
      case 23: memcpy(buffer, backRef07_1, 8); break;
      case 24: case 25: case 26: case 27: case 28: case 29: case 30: memcpy(buffer, backRef08_1, 8); break;
      case 31: memcpy(buffer, backRef15_1, 8); break;
      case 32: memcpy(buffer, backRef00_2, 8); break;
      case 33: memcpy(buffer, backRef01_2, 8); break;
      case 34: memcpy(buffer, backRef02_2, 8); break;
      case 35: memcpy(buffer, backRef03_2, 8); break;
      case 36: memcpy(buffer, backRef04_2, 8); break;
      case 37: memcpy(buffer, backRef05_2, 8); break;
      case 38: memcpy(buffer, backRef06_2, 8); break;
      case 48: memcpy(buffer, backRef00_3, 8); break;
      case 49: memcpy(buffer, backRef01_3, 8); break;
      case 50: memcpy(buffer, backRef02_3, 8); break;
      case 51: memcpy(buffer, backRef03_3, 8); break;
      case 52: memcpy(buffer, backRef04_3, 8); break;
      case 65: memcpy(buffer, backRef01_4, 8); break;
      case 66: memcpy(buffer, backRef02_4, 8); break;
      case 67: memcpy(buffer, backRef03_4, 8); break;
      case 80: memcpy(buffer, backRef00_5, 8); break;
      case 81: memcpy(buffer, backRef01_5, 8); break;
      case 82: memcpy(buffer, backRef02_5, 8); break;
      case 96: memcpy(buffer, backRef00_6, 8); break;
      case 97: memcpy(buffer, backRef01_6, 8); break;
      case 112: memcpy(buffer, backRef00_7, 8); break;
      case 113: memcpy(buffer, backRef01_7, 8); break;
      default: continue;
    }
    // This grid is 16x8 and has no offset
    uint8_t xPos = (i % 16) * 8; uint8_t yPos = (i / 16) * 8;
    DrawBufferArea(xPos, yPos, buffer);
  }
  // u8g2.updateDisplayArea(15 - (i % 16), 7 - (i / 16), 1, 1);
  DrawLevelDigits(level);
  UpdateLevelGraphic();
}

// Draws a 8x8 zone of pixels on the display
void DrawBufferArea(uint8_t xPos, uint8_t yPos, uint8_t* data) {
  for(int b = 0; b < 8; b++) {
    for(int p = 0; p < 8; p++) {
      // Only draw the pixels marked with 1 in the data
      if(data[b] & (1 << (7 - p))) {
      u8g2.drawPixel(xPos + p, yPos + b); }
    }
  }
}

// Draws a 8x8 zone of pixels on the display with a limit on the right side (define how many pixels are drawn horizontally)
void DrawBufferArea(uint8_t xPos, uint8_t yPos, uint8_t* data, int8_t limit, bool deleteEmpty) {
  if(limit == 0 && !deleteEmpty) return;
  for(int b = 0; b < 8; b++) {
    for(int p = 0; p < 8; p++) {
      // If it's within the limit, pixels are drawn, else they are left alone or deleted based on deleteEmpty
      if(!deleteEmpty) {
        if(data[b] & (1 << (7 - p)) && limit > p) {
        u8g2.drawPixel(xPos + p, yPos + b); }
      } else {
        u8g2.setDrawColor((limit > p ? 1 : 0));
        if(data[b] & (1 << (7 - p))) { 
        u8g2.drawPixel(xPos + p, yPos + b); }
      }
    }
  }
}

// DrawBufferArea WITH drawing color (0 - off, 1 - on, 2 - xor)
void DrawBufferArea(uint8_t xPos, uint8_t yPos, uint8_t* data, uint8_t color) {
  u8g2.setDrawColor(color);
  DrawBufferArea(xPos, yPos, data);
  u8g2.setDrawColor(1);
}

void UpdateLevelGraphic() {
  // Set a limit to how much of the progressbar is drawn in pixels horizontally
  int8_t pixelLimit = (int8_t)(((double)xp / needExp) * (double)120) + 4;
  // Layer 2 - Progressbar fill
  for(int i = 0; i < 92; i++) { // 92 instead of (15 * 7) as we're skipping the last 13 (empty)
    uint8_t buffer[8];
    switch(i) {
      case 4: memcpy(buffer, fillRef04_0, 8); break;
      case 5: memcpy(buffer, fillRef05_0, 8); break;
      case 6: memcpy(buffer, fillRef06_0, 8); break;
      case 7: memcpy(buffer, fillRef07_0, 8); break;
      case 8: case 9: case 10: case 11: case 12: case 13: memcpy(buffer, fillRef08_0, 8); break;
      case 14: memcpy(buffer, fillRef14_0, 8); break;
      case 18: memcpy(buffer, fillRef03_1, 8); break;
      case 19: memcpy(buffer, fillRef04_1, 8); break;
      case 20: memcpy(buffer, fillRef05_1, 8); break;
      case 21: memcpy(buffer, fillRef06_1, 8); break;
      case 32: memcpy(buffer, fillRef02_2, 8); break;
      case 33: memcpy(buffer, fillRef03_2, 8); break;
      case 34: memcpy(buffer, fillRef04_2, 8); break;
      case 46: memcpy(buffer, fillRef01_3, 8); break;
      case 47: memcpy(buffer, fillRef02_3, 8); break;
      case 60: memcpy(buffer, fillRef00_4, 8); break;
      case 61: memcpy(buffer, fillRef01_4, 8); break;
      case 62: memcpy(buffer, fillRef02_4, 8); break;
      case 75: memcpy(buffer, fillRef00_5, 8); break;
      case 76: memcpy(buffer, fillRef01_5, 8); break;
      case 90: memcpy(buffer, fillRef00_6, 8); break;
      case 91: memcpy(buffer, fillRef01_6, 8); break;
      default: continue;
    }
    // This grid is 15x7 and has a 4, 4 pixel offset
    uint8_t xPos = ((i % 15) * 8) + 4; uint8_t yPos = ((i / 15) * 8) + 4;
    DrawBufferArea(xPos, yPos, buffer, pixelLimit - xPos, true);
  } // Empty area is deleted to remove the old xp text
  DrawExpText();
  u8g2.sendBuffer();
}

// Draws the small 3x4 text that shows the amount of xp left till level up (the value shown is 100 times lower (99817 left, the screen shows: "998"))
void DrawExpText() {
  uint64_t xpLeft = needExp - xp;
  uint32_t expDivided = (uint32_t)(xpLeft / 100);
  uint8_t digitCount = getDigitCount(expDivided);
  u8g2.setDrawColor(2); // xor (invert color)
  // Drawing starts at 118; 5, for each digit we move to the left 4 pixels
  for(int i = 0; i < digitCount; i++) {
    uint8_t digit ;
    switch (i) {
      case 0: digit = expDivided % 10; break;
      case 1: digit = (expDivided / 10) % 10; break;
      case 2: digit = (expDivided / 100) % 10; break;
      case 3: digit = (expDivided / 1000) % 10; break;
      case 4: digit = (expDivided / 10000) % 10; break;
      case 5: digit = (expDivided / 100000) % 10; break;
      case 6: digit = (expDivided / 1000000) % 10; break;
      case 7: digit = (expDivided / 10000000) % 10; break;
      case 8: digit = (expDivided / 100000000) % 10; break;
      case 9: digit = (expDivided / 1000000000) % 10; break;
    } uint16_t charData = expNumberReferences[digit];
    for(int p = 0; p < 12; p++) {
      // Position offset is calculated based on the digits being 3x4, horizontal += p % 3; vertical += p / 3;
      uint8_t xPos = 118 - (i * 4) + (p % 3);
      uint8_t yPos = 5 + (p / 3);
      if(charData & (1 << (11 - p))) {
        u8g2.drawPixel(xPos, yPos);
      }
    }
  }
}

void DrawLvUpScreen() {
  lvUpMenuCooldown = millis(); // 15000ms of the level up screen
  currentContent5 = LevelUpMenu; // After level up screen, this will update u8g2
  updateDisplayCount = 30; // yes you DID fix this problem
  u8g2.clearBuffer();
  u8g2.clearDisplay();
  // Level up Graphic
  for(int i = 0; i < 114; i++) { // 114 instead of (16 * 8) as we're skipping the last 14 (empty)
    uint8_t buffer[8];
    switch(i) {
      case 0: memcpy(buffer, levRef00_0, 8); break;
      case 1: memcpy(buffer, levRef01_0, 8); break;
      case 2: memcpy(buffer, levRef02_0, 8); break;
      case 3: memcpy(buffer, levRef03_0, 8); break;
      case 4: memcpy(buffer, levRef04_0, 8); break;
      case 5: memcpy(buffer, levRef05_0, 8); break;
      case 6: memcpy(buffer, levRef06_0, 8); break;
      case 7: memcpy(buffer, levRef07_0, 8); break;
      case 8: memcpy(buffer, levRef08_0, 8); break;
      case 9: case 15: memcpy(buffer, levRef09_0, 8); break;
      case 10: memcpy(buffer, levRef10_0, 8); break;
      case 11: case 14: memcpy(buffer, levRef11_0, 8); break;
      case 12: memcpy(buffer, levRef12_0, 8); break;
      case 13: memcpy(buffer, levRef13_0, 8); break;
      case 16: memcpy(buffer, levRef00_1, 8); break;
      case 17: memcpy(buffer, levRef01_1, 8); break;
      case 18: memcpy(buffer, levRef02_1, 8); break;
      case 19: memcpy(buffer, levRef03_1, 8); break;
      case 20: memcpy(buffer, levRef04_1, 8); break;
      case 21: memcpy(buffer, levRef05_1, 8); break;
      case 22: memcpy(buffer, levRef06_1, 8); break;
      case 23: memcpy(buffer, levRef07_1, 8); break;
      case 24: case 30: memcpy(buffer, levRef08_1, 8); break;
      case 26: memcpy(buffer, levRef10_1, 8); break;
      case 27: case 31: memcpy(buffer, levRef11_1, 8); break;
      case 28: memcpy(buffer, levRef12_1, 8); break;
      case 29: memcpy(buffer, levRef13_1, 8); break;
      case 32: case 112: memcpy(buffer, levRef00_2, 8); break;
      case 33: memcpy(buffer, levRef01_2, 8); break;
      case 48: memcpy(buffer, levRef00_3, 8); break;
      case 49: case 113: memcpy(buffer, levRef01_3, 8); break;
      case 64: memcpy(buffer, levRef00_4, 8); break;
      case 80: memcpy(buffer, levRef00_5, 8); break;
      case 81: memcpy(buffer, levRef01_5, 8); break;
      case 96: memcpy(buffer, levRef00_6, 8); break;
      case 97: memcpy(buffer, levRef01_6, 8); break;
      default: continue;
    }
    // This grid is 16x8 and has no offset
    uint8_t xPos = (i % 16) * 8; uint8_t yPos = (i / 16) * 8;
    DrawBufferArea(xPos, yPos, buffer);
  }
}

void UpdateLvUpScreen(lvUpEffect state) {
  uint8_t digit1 = (uint8_t)(level % 10);
  uint8_t digit2 = (uint8_t)((level / 10) % 10);
  uint8_t digit3 = (uint8_t)((level / 100) % 10);
  if(state == DisplayLvValue) {
    Draw7segDigit(0, segmentNumberReferences[digit1]);
    Draw7segDigit(1, segmentNumberReferences[digit2]);
    Draw7segDigit(2, segmentNumberReferences[digit3]);
  } else if(state == FlashDontDisplay) {
    Draw7segDigit(0, emptyNumberSegment);
    Draw7segDigit(1, emptyNumberSegment);
    Draw7segDigit(2, emptyNumberSegment);
  } else if(state == Remove1stDigit) {
    Draw7segDigit(0, emptyNumberSegment);
    Draw7segDigit(1, segmentNumberReferences[digit2]);
    Draw7segDigit(2, segmentNumberReferences[digit3]);
  } else if(state == Remove2ndDigit) {
    Draw7segDigit(0, segmentNumberReferences[digit1]);
    Draw7segDigit(1, emptyNumberSegment);
    Draw7segDigit(2, segmentNumberReferences[digit3]);
  } else if(state == Remove3rdDigit) {
    Draw7segDigit(0, segmentNumberReferences[digit1]);
    Draw7segDigit(1, segmentNumberReferences[digit2]);
    Draw7segDigit(2, emptyNumberSegment);
  } u8g2.sendBuffer();
}

void ManageLvUpEffects() {
  if(millis() - lvUpMenuCooldown < 15000) {
    uint16_t timeDiff = (millis() - lvUpMenuCooldown) % 6750;
    if(timeDiff <= 750) { selectedEffect = DisplayLvValue; }
    else if(timeDiff <= 1500) { selectedEffect = FlashDontDisplay; } // First 3.75 seconds
    else if(timeDiff <= 2250) { selectedEffect = DisplayLvValue; }   // Flash level number
    else if(timeDiff <= 3000) { selectedEffect = FlashDontDisplay; }
    else if(timeDiff <= 3750) { selectedEffect = DisplayLvValue; } 
    else if(timeDiff <= 4500) { selectedEffect = Remove3rdDigit; }
    else if(timeDiff <= 5250) { selectedEffect = Remove2ndDigit; }   // Last 3 seconds
    else if(timeDiff <= 6000) { selectedEffect = Remove1stDigit; }   // Flash each number one at a time
    else if(timeDiff < 6750) { selectedEffect = FlashDontDisplay; }
    if(selectedEffect != lastEffect) {
      lastEffect = selectedEffect;
      UpdateLvUpScreen(selectedEffect);
    }
  } else { 
    if(currentContent5 == LevelUpMenu) {
      currentContent5 = LevelDisplay;
      DrawLevelGraphic();
    } 
  } 
}

// Higher level function that draws the level text using the Draw7segDigit function
void DrawLevelDigits(uint16_t lvNumber, bool refreshU8G2) {
  uint16_t digit1 = lvNumber % 10;
  uint16_t digit2 = (lvNumber / 10) % 10;
  uint16_t digit3 = (lvNumber / 100) % 10;
  Draw7segDigit(0, segmentNumberReferences[digit1]);
  if(digit2 != 0) { Draw7segDigit(1, segmentNumberReferences[digit2]); }
  if(digit3 != 0) { Draw7segDigit(2, segmentNumberReferences[digit3]); }
  if(refreshU8G2) u8g2.sendBuffer();
}

// Draws a 7-segment character at one of 3 digit positions (0 - Right-most, 1 - Middle, 2 - Left-most (small))
// Segments are a byte value and each of the 7 smallest bytes represent a segment (view scheme from line 496)
void Draw7segDigit(uint8_t digit, uint8_t segments, bool updateBuffer) {
  for(int i = 0; i < 7; i++) {
    uint8_t zoneCount; uint8_t xPos, yPos;
    bool VERTICAL = false;
    uint8_t horizontal, vertical;
    bool isDigit2 = (digit == 2);
    switch(i) { // Set the amount of zones needed to be drawn & drawing direction based on the segment
      case 0: case 6: zoneCount = 2; VERTICAL = false; break;
      case 3: zoneCount = 3; VERTICAL = false; break;
      default: zoneCount = 3; VERTICAL = true;
    }
    if(VERTICAL) { horizontal = 0; vertical = 1; }
    else { horizontal = 1; vertical = 0; }

    switch(digit) { // Get start position based on digit
      case 0: xPos = drawPosNSegments[i * 2]; yPos = drawPosNSegments[(i * 2) + 1]; break;
      case 1: xPos = drawPosNSegments[i * 2] - 28; yPos = drawPosNSegments[(i * 2) + 1]; break;
      case 2: xPos = drawPosSSegments[i * 2]; yPos = drawPosSSegments[(i * 2) + 1]; break;
    }
    for(int z = 0; z < zoneCount; z++) {
      // Based on horizontal and vertical values, the zones will draw towards the right (h = 1) or downwards (v = 1)
      uint8_t x = xPos + (z * 8 * horizontal);
      uint8_t y = yPos + (z * 8 * vertical);
      uint8_t buff[8];
      // Get zone to draw based on i (Segment nr.) and z (Zone nr. of the selected segment)
      switch(i) {
        case 0: switch(z) {
          case 0: memcpy(buff, segRefN0_0, 8); break;
          case 1: memcpy(buff, segRefN0_1, 8); break;
        } break;
        case 1: switch(z) {
          case 0: memcpy(buff, segRefN1_0, 8); break;
          case 1: memcpy(buff, (isDigit2 ? segRefS1_1 : segRefN1_1), 8); break; // If digit == 2, get the smaller version of the segment
          case 2: memcpy(buff, (isDigit2 ? segRefS1_2 : segRefN1_2), 8); break;
        } break;
        case 2: switch(z) {
          case 0: memcpy(buff, segRefN2_0, 8); break;
          case 1: memcpy(buff, (isDigit2 ? segRefS2_1 : segRefN2_1), 8); break;
          case 2: memcpy(buff, (isDigit2 ? segRefS2_2 : segRefN2_2), 8); break;
        } break;
        case 3: switch(z) {
          case 0: memcpy(buff, segRefN3_0, 8); break;
          case 1: memcpy(buff, segRefN3_1, 8); break;
          case 2: memcpy(buff, segRefN3_2, 8); break;
        } break;
        case 4: switch(z) {
          case 0: memcpy(buff, segRefN4_0, 8); break;
          case 1: memcpy(buff, segRefN4_1, 8); break;
          case 2: memcpy(buff, (isDigit2 ? segRefS4_2 : segRefN4_2), 8); break;
        } break;
        case 5: switch(z) {
          case 0: memcpy(buff, segRefN5_0, 8); break;
          case 1: memcpy(buff, (isDigit2 ? segRefS5_1 : segRefN5_1), 8); break;
          case 2: memcpy(buff, (isDigit2 ? segRefS5_2 : segRefN5_2), 8); break;
        } break;
        case 6: switch(z) {
          case 0: memcpy(buff, segRefN6_0, 8); break;
          case 1: memcpy(buff, segRefN6_1, 8); break;
        } break;
      }
      if(segments & (1 << (6 - i))) {
        DrawBufferArea(x, y, buff);
      } else {
        DrawBufferArea(x, y, buff, 0); // Erase empty segment area
      }
    }
  }
  if(updateBuffer) u8g2.sendBuffer();
}

void loop() {
  processMouse();
  delayMicroseconds(10);
  processKeyboard();
  delayMicroseconds(10);

  ManageSecondUpdates();

  ManageLvUpEffects();
  
  ReadUSBDataRequests();

  UpdateButtonStates();
  CheckHoldTime();

  UpdatePotPosition();
}

// Calls functions like secondUpdate(), secondUpdate2() and halfSecondUpdate()
void ManageSecondUpdates() {
  uint64_t timeDiff = millis() - secondTimer;

  if(timeDiff >= 500) { 
    if(timeDiff >= 1000) { secondTimer = millis(); } // Prevent lagging behind & spamming calls
    else { secondTimer += 500; } 
    
    halfSecond = !halfSecond;
    if(halfSecond) { secondUpdate2(); }
    else { secondUpdate(); } 
    halfSecondUpdate();
  }
}

void secondUpdate() { // Updates 1 time/s
  if(currentContent4 == OnlyKey) {
    KPSHistoryUpdate_KEY();
  } else if(currentContent4 == OnlyMouse) {
    KPSHistoryUpdate_MOUSE();
  } else {
    KPSHistoryUpdate();
  }

  if(stopwatchRunning) { stopwatchTime++; }
  if(timerRunning) { timerTime--; }

  UpdateDisplay4();
  UpdateTimeCounters(); 

  if(timerRunning && timerTime <= 0) { 
    FlickerDisplay4();
  }

  idleTimer++;
  // Once one of the conditions are met, start the save timer
  if(idleTimer >= 1800 || (keyCounter >= 200 && idleTimer >= 300)) InitSaving();
  if(saveTimer != 255) { saveTimer--;
  if(saveTimer == 0) { SaveData(); }
  else { UpdateSaveTimer(); } }

  updateDisplayCount--; 
  if(updateDisplayCount <= 0) {
    updateDisplayCount = 30;
    UpdateLevelGraphic();
  } 

  TwoSecondCounter = !TwoSecondCounter;
  // For each 2 second of total time, 1xp is given
  if(TwoSecondCounter) { xp++;
    if(xp >= needExp) { LevelUp(true); }
  }
  
  // If data stream is active return data in the specified format
  if(USBDataStream) {
    ReturnDataUSBSerial(streamType);
  }
}

void secondUpdate2() { // Updates 1 time/s HOWEVER this is called 500ms after secondUpdate()
  if(currentContent4 == OnlyKey || currentContent4 == OnlyMouse) {
    if(currentContent4 == OnlyKey) {
      KPSHistoryUpdate_KEY();
    } else if(currentContent4 == OnlyMouse) {
      KPSHistoryUpdate_MOUSE();
    } UpdateDisplay4();
  } 

  if(currentContent4 == Stopwatch || currentContent4 == SetTimer) { UpdateDisplay4(); }

  if(timerRunning && timerTime <= 0) { FlickerDisplay4(); }
}

void halfSecondUpdate() { // Updates 2 times/s
  UpdateWiFiState();
}

void InitSaving() {
  saveTimer = 60;
  keyCounter = -30000;
  idleTimer = -30000;
  if(currentContent4 != SaveDataManage && currentContent4 != SaveDataManage2) return; 
  lcd4.setCursor(0, 1);
  lcd4.print("SAVE            ");
}

void UpdateSaveTimer() {
  if(currentContent4 != SaveDataManage && currentContent4 != SaveDataManage2) return; 
  // Progressbar system
  for(int i = 0; i < 10; i++) {
    lcd4.setCursor(i + 4, 1);
    if(saveTimer >= ((10-i) * 6)) break;
    if(saveTimer >= (((10-i) * 6) - 1)) lcd4.write((char)0x00);
    else if(saveTimer >= (((10-i) * 6) - 2)) lcd4.write((char)0x01);
    else if(saveTimer >= (((10-i) * 6) - 3)) lcd4.write((char)0x02);
    else if(saveTimer >= (((10-i) * 6) - 4)) lcd4.write((char)0x03);
    else if(saveTimer >= (((10-i) * 6) - 5)) lcd4.write((char)0x04);
  } char buf[3]; itoa(saveTimer, buf, 10);
  lcd4.setCursor(14, 1); 
  if(saveTimer < 10) lcd4.write(' ');
  lcd4.print(buf);
}

void RedrawSaveTimer() {
  if(currentContent4 != SaveDataManage && currentContent4 != SaveDataManage2) return;
  if(saveTimer == 255) return; 
  lcd4.setCursor(0, 1);
  lcd4.print("SAVE            ");
    for(int i = 0; i < 10; i++) {
    lcd4.setCursor(i + 4, 1);
    if(saveTimer >= ((10-i) * 6)) lcd4.write(' ');
    else if(saveTimer >= (((10-i) * 6) - 1)) lcd4.write((char)0x00);
    else if(saveTimer >= (((10-i) * 6) - 2)) lcd4.write((char)0x01);
    else if(saveTimer >= (((10-i) * 6) - 3)) lcd4.write((char)0x02);
    else if(saveTimer >= (((10-i) * 6) - 4)) lcd4.write((char)0x03);
    else if(saveTimer >= (((10-i) * 6) - 5)) lcd4.write((char)0x04);
  } char buf[3]; itoa(saveTimer, buf, 10);
  lcd4.setCursor(14, 1); 
  if(saveTimer < 10) lcd4.write(' ');
  lcd4.print(buf);
}

void SaveData() {
  saveTimer = 255;
  uint16_t SavePos = (savePos + 1) % MAX_SAVE_POSITIONS_NVS;
  uint64_t timeGain = (millis() - lastSaveTime) / 1000;
  char bufr[6]; itoa(SavePos, bufr, 10);
  totalTime += timeGain; bestOrderIndex++;
  // Load all save data in 15 bytes
  uint8_t data[15];
  for(int i = 0; i < 15; i++) {
    if(i < 3) data[i] = (bestOrderIndex >> (i * 8)) & 0xFF; // 3 bytes (loaded as uint) - bestOrderIndex
    else if(i < 7) data[i] = (totalTime >> ((i - 3) * 8)) & 0xFF; // 3 Byte offset | 4 bytes (uint) - totalTime
    else if(i < 11) data[i] = (keyCount >> ((i - 7) * 8)) & 0xFF; // 7 Byte offset | 4 bytes (uint) - keyCount
    else if(i < 15) data[i] = (mouseCount >> ((i - 11) * 8)) & 0xFF; // 11 Byte offset | 4 bytes (uint) - mouseCount
  } prefs.putBytes(bufr, data, 15);
  savePos = SavePos;
  lastSaveTime = millis();
  keyCounter = 0; idleTimer = 0;
  if(currentContent4 != SaveDataManage && currentContent4 != SaveDataManage2) return;
  lcd4.setCursor(0, 1);
  lcd4.print("SAVED - Slot    ");
  lcd4.setCursor(13, 1);
  char buf[4]; itoa(savePos, buf, 10);
  lcd4.print(buf);
}

void GetLastSave_Load() {
  uint32_t bestIndex = 0; uint16_t bestPos = 0;
  for(int i = 0; i < MAX_SAVE_POSITIONS_NVS; i++) {
    char bufr[6]; itoa(i, bufr, 10);
    uint8_t loadbuf[19];
    prefs.getBytes(bufr, loadbuf, 19);
    uint32_t saveIndex = 0;
    for(int i = 0; i < 3; i++) { // Load the 3 bestOrderIndex bytes
      saveIndex |= (uint32_t)loadbuf[i] << (i * 8);
    } if(saveIndex > bestIndex) {
      bestIndex = saveIndex; bestPos = i;
    } // The slot with the biggest bestOrderIndex is selected to load
  } savePos = bestPos; bestOrderIndex = bestIndex;
  if(bestOrderIndex == 0) return;
  char bufr[6]; itoa(savePos, bufr, 10);
  uint8_t loadbuf[19];
  prefs.getBytes(bufr, loadbuf, 19);
  // Load all saved values in the loadbuf bytes
  for(int i = 0; i < 4; i++) {
    totalTime |= (uint32_t)loadbuf[i + 3] << (i * 8);
  } for(int i = 0; i < 4; i++) {
    keyCount |= (uint32_t)loadbuf[i + 7] << (i * 8);
  } for(int i = 0; i < 4; i++) {
    mouseCount |= (uint32_t)loadbuf[i + 11] << (i * 8);
  }
}

void UpdateWiFiState() {
  if(currentContent3 != YoutubeStatusMenu) { 
    if(WiFi.status() != WL_CONNECTED && millis() > 60000) { // timeout after 60s
      strcpy(errorMessage, "Connection time-out");
      currentContent3 = Failed; }
    if(WiFi.status() == WL_CONNECTED) { 
      currentContent3 = GettingAnalytics; 
      UpdateDisplay3();
      RequestYoutubeData();
    }
    if(WiFi.status() == WL_CONNECT_FAILED) { 
      strcpy(errorMessage, "Connection has failed");
      currentContent3 = Failed; }
    UpdateDisplay3(); }
  else { UpdateScrollingLinesYoutubeStatus(potValueDivided); }
}

void RequestYoutubeData() {
  if(HTTPrequested) return;
  HTTPrequested = true; // Request ONCE

  latestVideo.exists = false;
  latestShort.exists = false;

  // 0. Get current time 
  configTime(0, 0, "pool.ntp.org");
  struct tm timeinfo;

  if (getLocalTime(&timeinfo)) {
    now = time(nullptr);
    timeInitialised = true;
  } else {
    timeInitialised = false; // If this fails, the code still continues
  }

  HTTPClient http;

  // 1. Basic channel data | channelName & total Subscribers & total Views & total Videos
  {
    String URL_ChannelData = "https://www.googleapis.com/youtube/v3/channels?part=snippet,statistics,contentDetails&id=" + String(CHANNEL_ID) + "&key=" + String(API_KEY);
    JsonDocument document; 
    if(!HTTP_request(http, URL_ChannelData, document)) return;

    Channel.name = document["items"][0]["snippet"]["title"].as<String>();
    Channel.uploadsPlaylist = document["items"][0]["contentDetails"]["relatedPlaylists"]["uploads"].as<String>();
    Channel.subscribers = strtoull(document["items"][0]["statistics"]["subscriberCount"], nullptr, 10);
    Channel.views = strtoull(document["items"][0]["statistics"]["viewCount"], nullptr, 10);
    Channel.videoCount = strtoull(document["items"][0]["statistics"]["videoCount"], nullptr, 10);
  }

  String videoIDs[20];
  uint8_t videoIDCount = 0;
  String videoIDsRequest; // All video IDs in 1 string

  // 2. Latest video uploads on channel
  {
    String URL_VideoUploads = "https://www.googleapis.com/youtube/v3/playlistItems?part=snippet,contentDetails&playlistId=" + Channel.uploadsPlaylist + "&maxResults=20&key=" + String(API_KEY);
    JsonDocument document; 
    if(!HTTP_request(http, URL_VideoUploads, document)) return;

    for (JsonObject item : document["items"].as<JsonArray>()) {
      if(videoIDCount >= 20) break;
      videoIDs[videoIDCount] = item["contentDetails"]["videoId"].as<String>();
      if(videoIDsRequest.length() > 0) videoIDsRequest += ",";
      videoIDsRequest += videoIDs[videoIDCount];
      videoIDCount++;
    }
  }

  // 3. Get latest video & short data
  {
    String URL_VideoData = "https://www.googleapis.com/youtube/v3/videos?part=snippet,contentDetails,statistics&id=" + videoIDsRequest + "&key=" + String(API_KEY);
    JsonDocument document; 
    if(!HTTP_request(http, URL_VideoData, document)) return;

    for(int i = 0; i < videoIDCount; i++) {
      for (JsonObject item : document["items"].as<JsonArray>()) {
        if(item["id"].as<String>() == videoIDs[i]) { // Makes sure the videos are analyzed in order of newest uploaded
          String durationSTR = item["contentDetails"]["duration"].as<String>();
          uint64_t duration = ConvertVideoDuration(durationSTR);
          if(!latestVideo.exists && duration > 180) { // Long form video needs 3 minutes
            FillVideoData(item, latestVideo);
          }
          if(!latestShort.exists && duration <= 180) { // Shorts must be <= 3 minutes
            FillVideoData(item, latestShort);
          }
          break;
        }
      }
      if(latestVideo.exists && latestShort.exists) break;
    }
  }
  // Success on all of the above
  currentContent3 = YoutubeStatusMenu;
  FormatYoutubeStats();
  UpdateDisplay3();
  if(WiFi_on) { WiFi.disconnect(); WiFi.mode(WIFI_OFF); WiFi_on = false; }
}

bool HTTP_request(HTTPClient& client, const String& URL, JsonDocument& document) {
  client.begin(URL);
  int httpReturn = client.GET();
  if(httpReturn != HTTP_CODE_OK) { // Fail http
    strcpy(errorMessage, ("HTTP: " + client.errorToString(httpReturn)).c_str());
    currentContent3 = Failed; 
    client.end(); return false;
  }
  String returned = client.getString();
  client.end();

  DeserializationError error = deserializeJson(document, returned);
  if(error) { // Fail json
    strcpy(errorMessage, ("JSON: " + String(error.c_str())).c_str());
    currentContent3 = Failed; return false;
  }
  if (document["items"].size() == 0) { // Fail no channel
    strcpy(errorMessage, "JSON: No data was returned");
    currentContent3 = Failed; return false;
  }
  return true;
}

void FillVideoData(JsonObject item, videoData& video) {
  String id = item["id"].as<String>();
  String title = item["snippet"]["title"].as<String>();
  String publishDate = item["snippet"]["publishedAt"].as<String>();
  uint64_t views = strtoull(item["statistics"]["viewCount"], nullptr, 10);
  uint64_t likes = strtoull(item["statistics"]["likeCount"], nullptr, 10);
  uint64_t comments = strtoull(item["statistics"]["commentCount"], nullptr, 10);
  video.ID = id;
  video.title = title;
  video.views = views;
  video.likes = likes;
  video.comments = comments;
  uint16_t timeSections[6] = { 0, 0, 0, 0, 0, 0 }; // Year, Month, Day, Hour, Minute, Second
  formatUploadDate(publishDate, timeSections);
  video.uploadDate = calculateUploadDate(timeSections);

  video.exists = true;
}

// Converts the duration of a video (ISO 8601 string format) into just seconds (Examples: 'PT6M20S' = 380 / 'PT1H40M0S' = 6000)
uint64_t ConvertVideoDuration(String value) { // Starts as 'PT1M25S'
  uint64_t finalDuration = 0;
  uint32_t currentNumericValue = 0;
  for(int c = 2; c < value.length(); c++) { // Skip the first 'PT' characters
    if(isdigit(value[c])) {
      currentNumericValue *= 10;
      currentNumericValue += (value[c] - '0');
    } else {
      uint16_t multiplier = 1;
      switch(value[c]) {
        case 'H': multiplier = 3600; break;
        case 'M': multiplier = 60; break;
        case 'S': multiplier = 1; break;
      }
      finalDuration += (currentNumericValue * multiplier);
      currentNumericValue = 0;
    }
  } return finalDuration;
}

// Gets the uploadDate string (2026-09-07T14:32:18Z) and outputs in a uint16_t array of at least 6 spaces
void formatUploadDate(String uploadDate, uint16_t (&output)[]) {
  uint8_t currentValueIndex = 0;
  uint16_t currentValue = 0;
  uint16_t stringLength = uploadDate.length();
  for(int i = 0; i < stringLength; i++) {
    if(isdigit(uploadDate[i])) {
      currentValue *= 10; 
      currentValue += (uploadDate[i] - '0');
    } else {
      if(currentValue != 0) {
        output[currentValueIndex] = currentValue; 
        currentValueIndex++; 
      }
      currentValue = 0;
    }
  } 
}

String calculateUploadDate(const uint16_t timeSections[6]) {
  if(timeInitialised) {
    // Get seconds since upload using unix timestamps
    struct tm timestamp = {};
    timestamp.tm_year = timeSections[0] - 1900;
    timestamp.tm_mon = timeSections[1] - 1;
    timestamp.tm_mday = timeSections[2];
    timestamp.tm_hour = timeSections[3];
    timestamp.tm_min = timeSections[4];
    timestamp.tm_sec = timeSections[5];
    time_t timestampUnix = mktime(&timestamp);
    uint64_t dif = (uint64_t)(now - timestampUnix);

    // Leap years, monthly day counts, etc. are ignored and values are aproximated
    if(dif < 60) { uint8_t value = dif;
      if(value == 1) { return "1 second ago"; }
      else { return (String(value) + " seconds ago"); } 
    }
    else if(dif < 3600) { uint8_t value = (dif / 60);
      if(value == 1) { return "1 minute ago"; }
      else { return (String(value) + " minutes ago"); } 
    }
    else if(dif < 86400) { uint8_t value = (dif / 3600);
      if(value == 1) { return "1 hour ago"; }
      else { return (String(value) + " hours ago"); } 
    }
    else if(dif < 2629728) { uint8_t value = (dif / 86400);
      if(value == 1) { return "1 day ago"; }
      else { return (String(value) + " days ago"); } 
    }
    else if(dif < 31556736) { uint8_t value = (dif / 2629728);
      if(value == 1) { return "1 month ago"; }
      else { return (String(value) + " months ago"); } 
    }
    else { uint8_t value = (dif / 31556736);
      if(value == 1) { return "1 year ago"; }
      else { return (String(value) + " years ago"); } 
    }
  } else {
    return (String(timeSections[2]) + "/" + String(timeSections[1]) + "/" + String(timeSections[0]));
  }
}

void FormatYoutubeStats() {
  // 0 - Channel name
  YoutubeStatus[0][0] = (char)0x01; // Rombus
  YoutubeStatus[0][1] = ' ';        // Space
  uint8_t nameLength = min((int)Channel.name.length(), 30);
  for(int i = 0; i < nameLength; i++) {
    YoutubeStatus[0][i + 2] = Channel.name[i];
  } YoutubeStatus[0][nameLength + 2] = '\0'; // Null term
  lineCharCount[0] = nameLength + 2;

  GenerateStatusLine(YoutubeStatus[1], Channel.subscribers, " Subscribers", 16); // 1 - Subscriber count
  GenerateStatusLine(YoutubeStatus[2], Channel.views, " Views", 16); // 2 - View count
  GenerateStatusLine(YoutubeStatus[3], Channel.videoCount, " Videos", 16); // 3 - Video count

  strcpy(YoutubeStatus[4], "----------------");
  strcpy(YoutubeStatus[5], "Last Video:");
  
  PrintStringStatusLine(YoutubeStatus[6], latestVideo.title, 32, lineCharCount[6]); // 6 - Latest video

  strcpy(YoutubeStatus[7], "----------------");

  strcpy(YoutubeStatus[8], "  Views:");
  YoutubeStatus[8][0] = (char)0x03; 
  GenerateStatusLine2(YoutubeStatus[8], 8, latestVideo.views, 16); // 8 - Latest video views

  strcpy(YoutubeStatus[9], "  Likes:");
  YoutubeStatus[9][0] = (char)0x04;
  GenerateStatusLine2(YoutubeStatus[9], 8, latestVideo.likes, 16); // 9 - Latest video likes

  strcpy(YoutubeStatus[10], "  Comments:");
  YoutubeStatus[10][0] = (char)0x05;
  GenerateStatusLine2(YoutubeStatus[10], 11, latestVideo.comments, 16); // 10 - Latest video comments

  strcpy(YoutubeStatus[11], " :");
  YoutubeStatus[11][0] = (char)0x02;
  PrintWhitespaceStatusLine(YoutubeStatus[11], latestVideo.uploadDate, 2);

  strcpy(YoutubeStatus[12], "----------------");
  strcpy(YoutubeStatus[13], "Last Short:");

  PrintStringStatusLine(YoutubeStatus[14], latestShort.title, 32, lineCharCount[14]); // 14 - Latest short

  strcpy(YoutubeStatus[15], "----------------");

  strcpy(YoutubeStatus[16], "  Views:");
  YoutubeStatus[16][0] = (char)0x03;
  GenerateStatusLine2(YoutubeStatus[16], 8, latestShort.views, 16); // 16 - Latest short views

  strcpy(YoutubeStatus[17], "  Likes:");
  YoutubeStatus[17][0] = (char)0x04;
  GenerateStatusLine2(YoutubeStatus[17], 8, latestShort.likes, 16); // 17 - Latest short likes

  strcpy(YoutubeStatus[18], "  Comments:");
  YoutubeStatus[18][0] = (char)0x05;
  GenerateStatusLine2(YoutubeStatus[18], 11, latestShort.comments, 16); // 18 - Latest short comments

  strcpy(YoutubeStatus[19], " :");
  YoutubeStatus[19][0] = (char)0x02;
  PrintWhitespaceStatusLine(YoutubeStatus[19], latestShort.uploadDate, 2);

  HTTPrequested = false;
}

// Generates a line on a buffer (reference) variable + text (Ex: 12053 + " Views" -> "12053 Views")
void GenerateStatusLine(char (&buffer)[], uint64_t variable, const char text[], uint8_t characterLimit) {
  uint8_t digitCount = getDigitCount(variable);
  sprintf(buffer, "%llu", variable);

  uint32_t characters = strlen(text);
  for(int i = 0; i < characters; i++) {
    if(digitCount + i > characterLimit) { break; }
    buffer[i + digitCount] = text[i];
  } buffer[characters + digitCount] = '\0';
}

// Generates a line on a buffer (reference) text + variable (Ex: "  Likes:" + 8552 -> "  Likes:   8552")
void GenerateStatusLine2(char (&buffer)[], uint8_t startPos, uint64_t variable, uint8_t characterLimit) {
  uint8_t digitCount = getDigitCount(variable);
  char buff_numeric[digitCount + 1];
  sprintf(buff_numeric, "%llu", variable);
  uint8_t maxDigitCount = characterLimit - startPos;
  if(digitCount > maxDigitCount) digitCount = maxDigitCount;

  for(int i = 0; i < maxDigitCount; i++) {
    int8_t buffNumericPosition = (i - (maxDigitCount - digitCount));
    if(buffNumericPosition < 0) { buffer[i + startPos] = ' '; }
    else { buffer[i + startPos] = buff_numeric[buffNumericPosition]; }
  } buffer[characterLimit] = '\0';
}

// Prints a string on a status line with a character limit
void PrintStringStatusLine(char (&buffer)[], String line, uint8_t limit, int8_t& sizeRef) {
  uint16_t lineLength = min((uint8_t)line.length(), limit);
  for(int i = 0; i < lineLength; i++) {
    buffer[i] = line[i];
  } buffer[lineLength] = '\0';
  sizeRef = lineLength;
}

// Prints a string on a status line with an upload date
void PrintWhitespaceStatusLine(char (&buffer)[], String line, uint8_t start) {
  uint8_t lineLength = line.length();
  for(int i = start; i < 16; i++) {
    if((15 - i) < lineLength) {
      buffer[i] = line[i - (16 - lineLength)];
    } else {
      buffer[i] = ' ';
    }
  } buffer[16] = '\0';
}

// Checks serial for USB data requests (on 115200 baud or whatever the Serial baud is)
void ReadUSBDataRequests() {
  if (Serial.available()) {
    serialCommand = Serial.readStringUntil('\n');
    serialCommand.trim(); 
    serialCommand.toUpperCase();

    // Separate block for wiping 
    if(serialCommand == "NVS_WIPE" || serialCommand == "NVS_CLEAR" || serialCommand == "SAVE_WIPE" || serialCommand == "SAVE_CLEAR") {
      if(confirmWipeNVS) {
        Wipe_NVS();
      } else {
        confirmWipeNVS = true;
        Serial.println();
        Serial.println("You are about to wipe NVS data, to confirm, type \"NVS_WIPE\" again, to cancel, type anything else");
      }
    } else {
      confirmWipeNVS = false;
    }

    if(serialCommand == "DATA_REQUEST_INDICATIONS") {
      ReturnDataUSBSerial(WithIndications);
    } else if(serialCommand == "DATA_REQUEST_DIRECT_NEWLINE" || serialCommand == "DATA_REQUEST_NEWLINE") {
      ReturnDataUSBSerial(Direct_Newline);
    } else if(serialCommand == "DATA_REQUEST_DIRECT") {
      ReturnDataUSBSerial(Direct);
    } else if(serialCommand == "DATA_STREAM_INDICATIONS") {
      USBDataStream = true; streamType = WithIndications;
    } else if(serialCommand == "DATA_STREAM_DIRECT_NEWLINE" || serialCommand == "DATA_STREAM_NEWLINE") {
      USBDataStream = true; streamType = Direct_Newline;
    } else if(serialCommand == "DATA_STREAM_DIRECT") {
      USBDataStream = true; streamType = Direct;
    } else if(serialCommand == "REMOVE_DATA_STREAM" || serialCommand == "REMOVE_STREAM" || serialCommand == "STOP_DATA_STREAM" || serialCommand == "STOP_STREAM") {
      USBDataStream = false;
    } else if(serialCommand == "NVS_STATE_INDICATIONS") {
      ReturnNVSDataUSBSerial(WithIndications);
    } else if(serialCommand == "NVS_STATE_DIRECT_NEWLINE" || serialCommand == "NVS_STATE_REQUEST_NEWLINE") {
      ReturnNVSDataUSBSerial(Direct_Newline);
    } else if(serialCommand == "NVS_STATE_DIRECT") {
      ReturnNVSDataUSBSerial(Direct);
    } else if(serialCommand.startsWith("SET_SAVE")) {
      SetSaveDataUSBSerial(serialCommand.c_str());
    } else if(serialCommand.startsWith("HELP")) {
      HelpUSBSerial(serialCommand.c_str());
    } else {
      if(serialCommand != "NVS_WIPE" && serialCommand != "NVS_CLEAR" && serialCommand != "SAVE_WIPE" && serialCommand != "SAVE_CLEAR") {
        Serial.println();
        Serial.print("EX: The following is not a valid command: \""); Serial.print(serialCommand); Serial.println("\"");
      }
    }
  }
}

// Returns data like keyCount, mouseCount through USB serial
void ReturnDataUSBSerial(USBOutputFormat format) {
  Serial.println();

  double totalHours = (double)totalTime / 3600;
  uint32_t sessionTime = millis() / 1000;

  uint8_t charBufferSize = getDigitCount_h_mm_ss(sessionTime);
  char buf_session[charBufferSize];
  uint32_t seconds = sessionTime % 60;
  uint32_t minutes = (sessionTime / 60) % 60;
  uint32_t hours = sessionTime / 3600;
  sprintf(buf_session, "%d:%02d:%02d", hours, minutes, seconds);

  uint8_t charBuffer2Size = getDigitCount_h_count(totalHours);
  char buf_total[charBuffer2Size];
  sprintf(buf_total, "%.1f", totalHours);

  uint64_t xpLeft = needExp - xp;
  uint8_t xpPercent = (int8_t)(((double)xp / needExp) * (double)100);

  if(format == WithIndications) {
    Serial.print("Keys: "); Serial.println(keyCount);
    Serial.print("Clicks: "); Serial.println(mouseCount);
    Serial.print("Total-Time: "); Serial.print(buf_total); Serial.println("h");
    Serial.print("Up-Time: "); Serial.println(buf_session);
    Serial.print("Level "); Serial.print(level);
    Serial.print(" ["); Serial.print(xpPercent); Serial.print("%] - ");
    Serial.print(xpLeft); Serial.println(" left");
  } else if(format == Direct_Newline) {
    Serial.println(keyCount);
    Serial.println(mouseCount);
    Serial.println(buf_total);
    Serial.println(buf_session);
    Serial.println(level);
    Serial.println(xpPercent);
    Serial.println(xpLeft);
  } else if(format == Direct) {
    Serial.print(keyCount); Serial.print(" ");
    Serial.print(mouseCount); Serial.print(" ");
    Serial.print(buf_total); Serial.print(" ");
    Serial.print(buf_session); Serial.print(" ");
    Serial.print(level); Serial.print(" ");
    Serial.print(xpPercent); Serial.print(" ");
    Serial.println(xpLeft);
  }
} // Output:
// WithIndications - Prints each value on a new line with indications, looking like this: "Keys: 592 \n Clicks: 293 \n Total-Time: 0.5h \n Up-Time: 0:32:05 \n Level 2 [12%] - 69 left"
// Direct_Newline - Prints each value on a new line without indications, looking like this: "592 \n 293 \n 0.5 \n 0:32:05 \n 2 \n 12 \n 69"
// Direct - Prints each value on a single line separated by spaced, looking like this: "592 293 0.5 0:32:05 2 12 69"

// Returns NVS data like freeEntries, totalEntries
void ReturnNVSDataUSBSerial(USBOutputFormat format) {
  Serial.println();
  
  esp_err_t error = nvs_get_stats(NULL, &stats);
  if(error != ESP_OK) { 
    Serial.print("EX: Failed to get NVS data: ");
    Serial.println(esp_err_to_name(error));
    return; 
  }

  uint32_t used = stats.used_entries;
  uint32_t free = stats.free_entries;
  uint32_t total = stats.total_entries;
  uint32_t namespaces = stats.namespace_count;

  if(format == WithIndications) {
    Serial.print("Used Entries: "); Serial.print(used); Serial.print(" ["); Serial.print((used * 32)); Serial.println(" Bytes]");
    Serial.print("Free Entries: "); Serial.print(free); Serial.print(" ["); Serial.print((free * 32)); Serial.println(" Bytes]");
    Serial.print("Total Entries: "); Serial.print(total); Serial.print(" ["); Serial.print((total * 32)); Serial.println(" Bytes]");
    Serial.print("Namespaces: "); Serial.println(namespaces);
  } else if(format == Direct_Newline) {
    Serial.println(used);
    Serial.println(free);
    Serial.println(total);
    Serial.println(namespaces);
  } else if(format == Direct) {
    Serial.print(used); Serial.print(" ");
    Serial.print(free); Serial.print(" ");
    Serial.print(total); Serial.print(" ");
    Serial.println(namespaces);
  }
} // Output:
// WithIndications - Prints each value on a new line with indications, looking like this: "Used Entries: 250 [8000 Bytes] \n Free Entries: 375 [12000 Bytes] \n ..."
// Direct_Newline - Prints each value on a new line without indications, looking like this: "250 \n 375 \n 625 \n 1"
// Direct - Prints each value on a single line separated by spaced, looking like this: "250 375 625 1"

// Returns instructions on how to use commands in the USB serial by calling: "HELP" / "HELP REQUESTS" / etc.
void HelpUSBSerial(const char* command) {
  Serial.println();

  uint8_t sectionsRead = 0;
  char** sections = charSplit(command, ' ', sectionsRead);
  enum HelpSection section;
  if(sectionsRead == 1) { section = MainHelp; }
  else if(sectionsRead >= 2) {
    if(strcmp(sections[sectionsRead - 1], "REQUESTS") == 0) { section = DataRequests; }
    else if(strcmp(sections[sectionsRead - 1], "STREAMS") == 0) { section = DataStreams; }
    else if(strcmp(sections[sectionsRead - 1], "NVS") == 0) { section = NVSData; }
    else if(strcmp(sections[sectionsRead - 1], "SET_SAVE") == 0) { section = SetSaveData; }
    else if(strcmp(sections[sectionsRead - 1], "NVS_WIPE") == 0) { section = WipeNVS; }
    else { section = Invalid; } // if strcmp returns 0, then the char section is equal to comparison 
  }
  if(section == Invalid) {
    Serial.print("EX: The following help section does not exist, to see all valid sections, call \"HELP\": ");
    Serial.println(sections[sectionsRead - 1]);
  }

  charSplitDelete(sections, sectionsRead);

  if(section == Invalid) return;

  if(section == MainHelp) {
    Serial.println("In the USB serial, you can input the following commands to make the board return data / set data on the board:");
    Serial.println("Data requests | Call: \"DATA_REQUEST_INDICATIONS\" | Gets back data such as keyCount, mouseCount, totalTime back from the board once | Help: \"HELP REQUESTS\"");
    Serial.println("Data streams | Call: \"DATA_STREAM_INDICATIONS\" | Gets back data such as keyCount, mouseCount, totalTime back from the board continuously 1 time/s | Help: \"HELP STREAMS\"");
    Serial.println("NVS Data requests | Call: \"NVS_STATE_INDICATIONS\" | Gets back data such as freeNVSEntries, usedNVSEntries, back from the board once | Help: \"HELP NVS\"");
    Serial.println("Save Data Setting | Call: \"SET_SAVE ...\" | Sets save data in the board by providing arguments like keyCount, mouseCount, ... | Help: \"HELP SET_SAVE\"");
    Serial.println("Wipe NVS (Clear) | Call: \"NVS_WIPE\" | Wipes clean the ESP's NVS Flash | Help: \"HELP NVS_WIPE\"");
    Serial.println("For more information on a topic, call the section's Help command: (Example: \"HELP REQUESTS\" for Data requests)");
  } else if(section == DataRequests) {
    Serial.println("Data Requests | This function returns data you would see on the displays, returning the following data through serial: KeyCount, MouseCount, TotalTime, UpTime, Level + Progress / XpLeft");
    Serial.println("This function can be called in 3 different ways:");
    Serial.println("With Indications | Call: \"DATA_REQUEST_INDICATIONS\" | Prints each value on a new line with indications, looking like this: \"Keys: 592 \\n Clicks: 293 \\n Total-Time: 0.5h \\n Up-Time: 0:32:05 \\n Level 2 [12%] - 69 left\"");
    Serial.println("Direct_Newline | Call: \"DATA_REQUEST_DIRECT_NEWLINE\" | Prints each value on a new line without indications, looking like this: \"592 \\n 293 \\n 0.5 \\n 0:32:05 \\n 2 \\n 12 \\n 69\"");
    Serial.println("Direct | Call: \"DATA_REQUEST_DIRECT\" | Prints each value on a single line separated by spaced, looking like this: \"592 293 0.5 0:32:05 2 12 69\"");
  } else if(section == DataStreams) {
    Serial.println("Data Streams | This function works like a data request that returns 1 time a second once set up");
    Serial.println("This function can be called in 3 different ways:");
    Serial.println("With Indications | Call: \"DATA_STREAM_INDICATIONS\" | Prints each value on a new line with indications, looking like this: \"Keys: 592 \\n Clicks: 293 \\n Total-Time: 0.5h \\n Up-Time: 0:32:05 \\n Level 2 [12%] - 69 left\"");
    Serial.println("Direct_Newline | Call: \"DATA_STREAM_DIRECT_NEWLINE\" | Prints each value on a new line without indications, looking like this: \"592 \\n 293 \\n 0.5 \\n 0:32:05 \\n 2 \\n 12 \\n 69\"");
    Serial.println("Direct | Call: \"DATA_STREAM_DIRECT\" | Prints each value on a single line separated by spaced, looking like this: \"592 293 0.5 0:32:05 2 12 69\"");
    Serial.println("Data streams can be changed by calling the function once more, they can also be stopped / removed by calling: \"REMOVE_DATA_STREAM\"");
  } else if(section == NVSData) {
    Serial.println("NVS Data | This function returns the board's current NVS data, returning the following data through serial: UsedEntries, FreeEntries, TotalEntries, Namespaces");
    Serial.println("This function can be called in 3 different ways:");
    Serial.println("WithIndications | Call: \"NVS_STATE_INSTRUCTIONS\" | Prints each value on a new line with indications, looking like this: \"Used Entries: 250 [8000 Bytes] \\n Free Entries: 375 [12000 Bytes] \\n ...\"");
    Serial.println("Direct_Newline | Call: \"NVS_STATE_DIRECT_NEWLINE\" | Prints each value on a new line without indications, looking like this: \"250 \\n 375 \\n 625 \\n 1\"");
    Serial.println("Direct | Call: \"NVS_STATE_NEWLINE\" | Prints each value on a single line separated by spaced, looking like this: \"250 375 625 1\"");
  } else if(section == SetSaveData) {
    Serial.println("Save Data Setting | This function creates a new save with the values you input in this order: KeyCount, MouseCount, TotalTime (seconds), bestOrderIndex (save usage), savePosition");
    Serial.println("This function can be called in 3 different ways:");
    Serial.println("\"SET_SAVE 20712 3596 95247\" | Sets Keys, Clicks, and Total Time in that order, speparated by spaces (bestOrderIndex and savePosition are selected automatically)");
    Serial.println("\"SET_SAVE 20712 3596 95247 593\" | Sets Keys, Clicks, Total Time and bestOrderIndex in that order, bestOrderIndex using to count NVS save usage (savePosition is selected automatically)");
    Serial.println("\"SET_SAVE 20712 3596 95247 593 42\" | Sets Keys, Clicks, Total Time, bestOrderIndex and savePosition in that order");
  } else if(section == WipeNVS) {
    Serial.println("Wipe NVS (Clear) | This function wipes the NVS flash sector on your board clean");
    Serial.println("This function must be called 2 times to confirm & make the function run, getting the following warning:");
    Serial.println("\"You are about to wipe NVS data, to confirm, type \"NVS_WIPE\" again, to cancel, type anything else\"");
    Serial.println("! THIS ACTION IS NOT REVERSIBLE ! Write down your stats to prevent total loss when doing this");
    Serial.println("This will also wipe the ESP's WiFi NVS data, that will have to be regenerated");
  }
}

// Sets save data based on given arguments in USB Serial
void SetSaveDataUSBSerial(const char* command) {
  Serial.println();

  uint32_t _keys = 0, _clicks = 0, _totalTime = 0;
  uint32_t _bestOrderIndex = bestOrderIndex + 1;
  uint32_t _savePosition = savePos + 1;
  enum ExpectedSaveValue expected = s_SET_SAVE;

  // Command space splitting
  uint8_t sectionsRead = 0;
  char** sections = charSplit(command, ' ', sectionsRead);
  if(sectionsRead < 4 || sectionsRead > 6) {
    Serial.println("EX: SET_SAVE requires 3-5 arguments: KeyCount, MouseCount, TotalTime, BestOrderIndex, SavePosition (last 2 are optional)");
    charSplitDelete(sections, sectionsRead);
    return;
  }

  for(int i = 0; i < sectionsRead; i++) {
    if(sections[i][0] == '\0') { continue; }
    else {
      if(expected == s_SET_SAVE) {
        // Skip 1st section that's "SET_SAVE"
        expected = s_keys;
      } else {
        uint32_t* value= &_keys;
        char valueName[19]; 
        switch(expected) {
          case s_keys: value = &_keys; strcpy(valueName, "1 - KeyCount"); break;
          case s_clicks: value = &_clicks; strcpy(valueName, "2 - MouseCount"); break;
          case s_totalTime: value = &_totalTime; strcpy(valueName, "3 - TotalTime"); break;
          case s_bestOrderIndex: value = &_bestOrderIndex; strcpy(valueName, "4 - BestOrderIndex"); break;
          case s_savePosition: value = &_savePosition; strcpy(valueName, "5 - SavePosition"); break;
        }
        try {
          *value = parseUint32(sections[i]);
        } catch(std::invalid_argument& e) {
          Serial.print(e.what());
          Serial.print(valueName);
          Serial.print(" | -> \"");
          Serial.print(sections[i]);
          Serial.println("\"");
          // Prints something like: EX: Exception for: 1 - KeyCount | -> "5D92"
          charSplitDelete(sections, sectionsRead);
          return;
        }

        switch(expected) {
          case s_keys: expected = s_clicks; break;
          case s_clicks: expected = s_totalTime; break;
          case s_totalTime: expected = s_bestOrderIndex; break;
          case s_bestOrderIndex: expected = s_savePosition; break;
          default: break; // No more values to read, break reading process
        }
      }
    }
  }

  charSplitDelete(sections, sectionsRead);

  keyCount = _keys;
  mouseCount = _clicks;
  totalTime = _totalTime;
  bestOrderIndex = _bestOrderIndex;
  savePos = _savePosition % MAX_SAVE_POSITIONS_NVS;
  SaveData();
  Serial.println("Save Data succesfully inserted, restarting ESP...");
  delay(50);
  ESP.restart();
} // Accepted calls:
// SET_SAVE 20712 3596 95247 | Sets Keys, Clicks, and Total Time in that order, speparated by spaces (bestOrderIndex and savePosition are selected automatically)
// SET_SAVE 20712 3596 95247 593 | Sets Keys, Clicks, Total Time and bestOrderIndex in that order, bestOrderIndex using to count NVS save usage (savePosition is selected automatically)
// SET_SAVE 20712 3596 95247 593 42 | Sets Keys, Clicks, Total Time, bestOrderIndex and savePosition in that order

uint32_t parseUint32(const char* str) {
  if(str == nullptr || *str == '\0') {
    throw std::invalid_argument("EX: Input was empty for the following value: ");
  }

  uint32_t finalR = 0;

  for(int i = 0; str[i] != '\0'; i++) {
    if(!isdigit(str[i])) {
      throw std::invalid_argument("EX: Input isn't a number / in the correct format: ");
    }
    uint8_t digit = str[i] - '0';
    if(finalR > (UINT32_MAX - digit) / 10) {
      throw std::invalid_argument("EX: Input exceeds uint32_t range (max: 4`294`967`295): ");
    }
    finalR *= 10; finalR += digit;
  }

  return finalR;
}

// Works like C# string.split(' '); (! WARNING: this allocates memory on heap, you must call charSplitDelete() after !)
char** charSplit(const char* str, char delimiter, uint8_t& count) {
  count = 1;
  for(const char* p = str; *p != '\0'; p++) {
    if(*p == delimiter) { count++; }
  }

  char** result = new char*[count];
  uint8_t index = 0;
  const char* start = str;

  for (const char* p = str;; p++) {
    if (*p == delimiter || *p == '\0') {
      size_t length = p - start;
      result[index] = new char[length + 1];
      memcpy(result[index], start, length);
      result[index][length] = '\0';
      index++;
      if (*p == '\0') { break; }
      start = p + 1;
    }
  }

  return result;
}

// Deletes the char** generated by charSplit() (! should ALWAYS be called after charSplit() !)
void charSplitDelete(char**& sections, uint8_t sectionsRead) {
  for(int d = 0; d < sectionsRead; d++) {
    delete[] sections[d];
  } 
  delete[] sections;
  sections = nullptr;
}

void Wipe_NVS() {
  nvs_flash_erase();
  nvs_flash_init();
  delay(100);
  ESP.restart();
}

// CONTINUE CLEAN UP STARTING FROM LINE 1409, AND ADD A BUTTON PRESS SYSTEM TO WORK BOTH WITH PCF AND REGULAR GPIOs KTHX BAIIIU

#include <Arduino.h>

#include <FastLED.h>

#include <MicroOscSlip.h>

#include <M5_PbHub.h>

#include <M5_Encoder.h>

#include <VL53L0X.h>

MicroOscSlip<128> monOsc(&Serial);
VL53L0X myTOF;
M5_Encoder myEncoder;
CRGB pixelAtom;
M5_PbHub myPbHub;

unsigned long monChronoDepart;

void setup()
{
  Serial.begin(115200);
  FastLED.addLeds<WS2812, 27, GRB>(&pixelAtom, 1);
  Wire.begin();
  myPbHub.begin();
  myPbHub.setPixelCount(0, 1);
  myTOF.init();
  myEncoder.begin();

  pixelAtom = CRGB(255, 0, 0);
  FastLED.show();

  delay(1000);
  pixelAtom = CRGB(255, 255, 0);
  FastLED.show();

  delay(1000);
  pixelAtom = CRGB(0, 255, 0);
  FastLED.show();

  delay(1000);
  pixelAtom = CRGB(0, 0, 0);
  FastLED.show();

  delay(1000);
}

void loop()
{
  myEncoder.update();

  uint16_t mesure = myTOF.readRangeSingleMillimeters();
  int potentiometre = myPbHub.analogRead(2);
  int capteur = myPbHub.analogRead(1);
  int key = myPbHub.digitalRead(0);
  int valeurEncodeur = myEncoder.getEncoderRotation();
  int changementEncodeur = myEncoder.getEncoderChange();
  int etatBouton = myEncoder.getButtonState();

  if (millis() - monChronoDepart >= 20)
  {
    monChronoDepart = millis();
    // monOsc.sendInt("/tof", mesure);
    // monOsc.sendInt("/light", capteur);
    // monOsc.sendInt("/angle", potentiometre);
    // monOsc.sendInt("/key", key);
    monOsc.sendInt("/boutonEncodeur", etatBouton);
    monOsc.sendInt("/encodeur", valeurEncodeur);
    monOsc.sendInt("/change", changementEncodeur);

    if (changementEncodeur < 0) {
      myEncoder.setLEDColorLeft(255, 255, 255);
      myEncoder.setLEDColorRight(0, 0, 0);
    } else if (changementEncodeur > 0) {
      myEncoder.setLEDColorRight(255, 255, 255);
      myEncoder.setLEDColorLeft(0, 0, 0);
    } else {
      myEncoder.setLEDColorLeft(0, 0, 0);
      myEncoder.setLEDColorRight(0, 0, 0);
    }
  }
}

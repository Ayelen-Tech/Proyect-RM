
#include <AFMotor.h>

AF_DCMotor motor1(1, MOTOR12_1KHZ);
AF_DCMotor motor2(2, MOTOR12_1KHZ);
AF_DCMotor motor3(3, MOTOR34_1KHZ);
AF_DCMotor motor4(4, MOTOR34_1KHZ);

int velocidad = 255;

void setup() {
  Serial.begin(9600);
  while (!Serial);           
  Serial.println("STATUS:OK");
}

void loop() {
  if (Serial.available() > 0) {
    char cmd = (char)Serial.read();

    switch (cmd) {
      case 'F': adelante();   break;
      case 'B': atras();      break;
      case 'L': izquierda();  break;
      case 'R': derecha();    break;
      case 'S': detener();    break;

      case 'V': {
        // Leer dígito de velocidad (timeout 100 ms)
        unsigned long t = millis();
        while (!Serial.available() && millis() - t < 100);
        if (Serial.available()) {
          char n = (char)Serial.read();
          if (n >= '0' && n <= '9')
            velocidad = map(n - '0', 0, 9, 80, 255);
        }
        break;
      }
    }
  }
}

// ── Movimientos ───────────────────────────────────────────────────────

void adelante() {
  motor1.setSpeed(velocidad); motor1.run(FORWARD);
  motor2.setSpeed(velocidad); motor2.run(FORWARD);
  motor3.setSpeed(velocidad); motor3.run(FORWARD);
  motor4.setSpeed(velocidad); motor4.run(FORWARD);
}

void atras() {
  motor1.setSpeed(velocidad); motor1.run(BACKWARD);
  motor2.setSpeed(velocidad); motor2.run(BACKWARD);
  motor3.setSpeed(velocidad); motor3.run(BACKWARD);
  motor4.setSpeed(velocidad); motor4.run(BACKWARD);
}

void izquierda() {
  motor1.setSpeed(velocidad); motor1.run(FORWARD);
  motor2.setSpeed(velocidad); motor2.run(BACKWARD);
  motor3.setSpeed(velocidad); motor3.run(BACKWARD);
  motor4.setSpeed(velocidad); motor4.run(FORWARD);
}

void derecha() {
  motor1.setSpeed(velocidad); motor1.run(BACKWARD);
  motor2.setSpeed(velocidad); motor2.run(FORWARD);
  motor3.setSpeed(velocidad); motor3.run(FORWARD);
  motor4.setSpeed(velocidad); motor4.run(BACKWARD);
}

void detener() {
  motor1.setSpeed(0); motor1.run(RELEASE);
  motor2.setSpeed(0); motor2.run(RELEASE);
  motor3.setSpeed(0); motor3.run(RELEASE);
  motor4.setSpeed(0); motor4.run(RELEASE);
}

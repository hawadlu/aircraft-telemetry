import machine
import time

led = machine.Pin('LED', machine.Pin.OUT) #configure LED Pin as an output pin and create and led object for Pin class

while True:
    led.value(True)  #turn on the LED
    time.sleep(0.1)
    led.value(False)  #turn off the LED
    time.sleep(0.1)
    print("Hello world")
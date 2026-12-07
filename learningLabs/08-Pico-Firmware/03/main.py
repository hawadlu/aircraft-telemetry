import machine
import time

led = machine.Pin('LED', machine.Pin.OUT) #configure LED Pin as an output pin and create and led object for Pin class

INTIALISING_BLINK_SPEED = 0.1
ERROR_BLINK_SPEED = 0.5

def initialising():
    # A rapid blink will main initialising
    for i in range(1, 10):
        led.value(True)
        time.sleep(INTIALISING_BLINK_SPEED)
        led.value(False)
        time.sleep(INTIALISING_BLINK_SPEED)

def running():
    # A solid LED will indicate normal function
    led.value(True)
    time.sleep(5)
    led.value(False)

def error():
    # A slow flashing Led will indicate an error
    for i in range(1, 10):
        led.value(True)
        time.sleep(ERROR_BLINK_SPEED)
        led.value(False)
        time.sleep(ERROR_BLINK_SPEED)


def main():
    while True:
        initialising()
        running()
        error()


main()
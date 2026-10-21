module FameBoy.Test.ApuTests

open FameBoy.Apu
open FameBoy.Hardware
open NUnit.Framework

let private setupApu () =
    let apu = createApu 1024
    apu.Registers[Io.Nr52] <- 0x80uy // APU on
    apu

let private status (apu: Apu) bit =
    apu.Registers[Io.Nr52] &&& (1uy <<< bit) <> 0uy

// Triggers a channel with its DAC on, steps once, then turns the DAC off and steps again
let private playThenDacOff (apu: Apu) dacReg dacOn trigReg bit =
    apu.Registers[dacReg] <- dacOn
    apu.Registers[trigReg] <- 0x80uy
    stepApu apu
    Assert.That(status apu bit, Is.True, "channel on after trigger")
    apu.Registers[dacReg] <- 0uy
    stepApu apu
    Assert.That(status apu bit, Is.False, "channel off once its DAC is off")

[<Test>]
let ``Writing NR12 with the DAC off stops channel 1`` () =
    playThenDacOff (setupApu ()) Io.Nr12 0xF0uy Io.Nr14 0

[<Test>]
let ``Writing NR22 with the DAC off stops channel 2`` () =
    let apu = setupApu ()
    playThenDacOff apu Io.Nr22 0xF0uy Io.Nr24 1
    Assert.That(apu.Channel2.Enabled, Is.False)

[<Test>]
let ``Clearing NR30 bit 7 stops channel 3`` () =
    playThenDacOff (setupApu ()) Io.Nr30 0x80uy Io.Nr34 2

[<Test>]
let ``Writing NR42 with the DAC off stops channel 4`` () =
    playThenDacOff (setupApu ()) Io.Nr42 0xF0uy Io.Nr44 3

[<Test>]
let ``Volume 0 with envelope increase keeps the DAC on`` () =
    let apu = setupApu ()
    apu.Registers[Io.Nr22] <- 0x08uy // volume 0, increasing: DAC on
    apu.Registers[Io.Nr24] <- 0x80uy
    stepApu apu
    Assert.That(status apu 1, Is.True)

[<Test>]
let ``A trigger with the DAC off leaves the channel off`` () =
    let apu = setupApu ()
    apu.Registers[Io.Nr22] <- 0uy
    apu.Registers[Io.Nr24] <- 0x80uy
    stepApu apu
    Assert.That(status apu 1, Is.False)

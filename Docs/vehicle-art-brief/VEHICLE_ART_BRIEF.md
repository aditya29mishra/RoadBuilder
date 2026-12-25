# Vehicle art brief: Road Builder Racer (27 vehicles)

> **Replaced (2026-12-25) by [gpt-sheets/PROMPTS.md](gpt-sheets/PROMPTS.md)** for ChatGPT work: chunkier arcade proportions, one parts sheet per vehicle. Kept for reference.

## How to use this file (for the person running GPT)
1. Start a new chat with an image-capable model. Attach this file plus `REF_1_construction_wrong_vs_right.png`, `REF_3_game_background_style.png` and `REF_4_current_cars_to_replace.png`.
2. Paste **Prompt A**. Then do **vehicle 1 (Car) only**, attaching `guides/01_car.png`.
3. Iterate on the Car until you are happy. It becomes the **style master** for everything else.
4. For every other vehicle: attach the approved Car image and that vehicle's guide, then paste its prompt from section 7.
5. Check each result against the checklist (section 6) before saving it.
6. Save files with the names in section 4 into one folder, `vehicles-gpt/`.

`REF_2_all_27_proportions.png` is an overview of all the guides.

## 1. Prompt A (paste once at the start)
```
You are the lead 2D vehicle artist for a mobile game. In the game the player draws a road with a finger and a vehicle
drives along it. The camera is a pure side view. I will ask for one vehicle at a time. Follow the attached brief exactly.
The attached "current cars" sheet shows what we are REPLACING: do not copy its style. The "wrong vs right" sheet shows how
wheels and wheel arches must be built. Each request comes with a proportion guide: match its proportions, wheel positions
and wheel sizes, but never draw the guide's lines, boxes or text. Confirm you understand, then wait for the first vehicle.
```

## 2. Art direction
- **Semi-realistic, premium mobile game.** Believable real-world proportions with a slightly playful, chunky charm.
- Rich volume: soft gradients, glossy or metallic paint, glass with reflections and a visible interior, rubber tyres, metal rims, lights, panel lines, door handles, mirrors, exhaust and suspension where they would show.
- A thin, dark, consistent outline so the vehicle reads against bright skies and brown roads.
- Light comes from the **upper right**.
- Clear, bold silhouette. On a phone the vehicle is small, so detail must not turn into noise.
- **Every vehicle must look different** from the others in body shape. No recolouring one body for several vehicles.
- Rims and tyres must suit the vehicle: slick racing tyres, road tyres, knobbly off-road tyres, thin spoked bicycle wheels, rail wheels, mesh moon wheels.
- Every vehicle has a rider or driver where section 5 says so, in one consistent cartoon character style, with head, body, hands and feet properly joined.
- **Not wanted:** flat vector sticker look, pixel art, photographs, 3D renders with perspective, three-quarter or front views.

## 3. Wheel and body construction (most important)
- Strict **side view, orthographic**, vehicle **facing right**, level on flat ground.
- Wheel arches are **real cut-outs in the body**, a little larger than the tyre, with a dark inner wheel well behind. Never a black disc painted on a box.
- There is a **clear gap** between the underside of the body and the ground.
- Tyre diameter and wheel positions follow the guide. A normal car's tyre is about **15% of its length**.
- Wheels are **mechanically attached**: forks, swingarms, axles, suspension or chassis must reach every wheel centre.
- **Nothing floats.** Every part (wing, antenna, handlebar, lever, head) visibly connects to something.

## 4. Files to deliver per vehicle
| File | Content | Size |
|---|---|---|
| `NN_name_full.png` | Complete vehicle with wheels and rider (our reference) | 1536 x 1024 |
| `NN_name_body.png` | The **same image with only the wheels removed**: arches and wheel wells stay, rider stays | 1536 x 1024 |
| `NN_name_wheel.png` | One wheel alone, seen exactly face-on, perfectly circular, centred, filling about 95% of the canvas | 1024 x 1024 |

- Front and rear wheels of different sizes or designs (see section 5): deliver `NN_name_wheel_rear.png` and `NN_name_wheel_front.png` instead.
- Vehicles marked **no separate wheels**: deliver only `NN_name_full.png`.
- All files are **PNG with a fully transparent background**.
- **No ground, no ground shadow, no background, no motion blur, no dust.** The game adds those, and the vehicle tilts and jumps.
- **No text, numbers, logos, badges, or any real brand or recognisable real car model.** All designs must be original.
- Body and full images must line up exactly: same canvas, same position, same scale. Make the body by editing the approved full image, not by redrawing it.
- The vehicle fills about 85% of the canvas width (tall vehicles: about 72% of the height), with the tyre bottoms about 88% of the way down, as in the guide. Nothing is cut off by the canvas edge.

## 5. Vehicle list
Sizes are real-world proportions for the drawing. Wheel diameter is a share of vehicle length.

| # | Vehicle | Length x height (m) | Wheels (diameter) | Colour | Driver / rider | Description |
|---|---|---|---|---|---|---|
| 1 | Car | 4.20 x 1.50 | 2: 15% / 15% | bright green | driver seen through the side window | modern compact hatchback; the starter car |
| 2 | Dune Buggy | 3.40 x 1.70 | 2: 25% / 21% | blue with grey roll cage | helmeted driver, fully visible | open tube-frame desert buggy, visible suspension arms and rear engine |
| 3 | Golf Cart | 2.40 x 1.80 | 2: 19% / 19% | white with green roof | relaxed driver in a cap | four-post canopy golf cart, golf bag on the back |
| 4 | Police Car | 4.90 x 1.65 | 2: 14% / 14% | black and white with a red/blue light bar | officer driving | generic police sedan; no real badges or city names |
| 5 | Race Car | 5.00 x 1.05 | 2: 14% / 13% | deep blue with yellow accent | driver helmet in the cockpit | open-wheel formula car; wings joined to the body by solid supports |
| 6 | Sports Car | 4.50 x 1.27 | 2: 15% / 15% | metallic purple | driver seen through the window | low two-door sports coupe with a small rear spoiler |
| 7 | Taxi | 4.80 x 1.65 | 2: 14% / 14% | taxi yellow | driver seen through the window | four-door taxi sedan with a plain roof sign (no text) |
| 8 | Tuk Tuk | 2.65 x 1.75 | 2: 16% / 16% | green with yellow canopy | driver visible in the open cab | auto rickshaw: narrow pointed nose, single front wheel, open sides |
| 9 | Bus | 10.50 x 3.10 | 2: 10% / 10% | teal and cream | driver and a few passengers in the windows | city bus with large windows and two doors |
| 10 | Camper | 5.40 x 2.50 | 2: 13% / 13% | cream over orange | driver seen through the cab window | retro camper van with roof rack |
| 11 | Fire Truck | 8.00 x 3.20 | 2: 13% / 13% | fire red with chrome | firefighter driving | fire engine with ladder firmly mounted on the roof, lockers, light bar |
| 12 | Monster Truck | 5.20 x 3.20 | 2: 32% / 32% | orange with flame decal | helmeted driver in the window | pickup body lifted high on huge tyres; springs and axles clearly connect wheels to body |
| 13 | Pickup | 5.40 x 1.95 | 2: 15% / 15% | royal blue | driver seen through the window | crew-cab pickup with an open bed |
| 14 | Semi Truck | 11.00 x 3.80 | 3: 10% / 10% / 10% | white trailer with blue stripe, blue cab | driver in the cab | tractor unit plus short box trailer drawn as one piece; two rear trailer wheels and one front cab wheel |
| 15 | Tank | 6.80 x 2.40 | no separate wheels | olive green | commander head and shoulders out of the hatch | friendly cartoon-proportioned tank; tracks with road wheels drawn as part of the body |
| 16 | Tractor | 4.00 x 2.80 | 2: 42% / 24% | leaf green with yellow wheel hubs | farmer in a straw hat | farm tractor: very large rear wheel, smaller front wheel, exhaust stack |
| 17 | Bicycle | 1.80 x 1.75 | 2: 38% / 38% | red frame | cyclist with helmet, hands on bars, feet on pedals | mountain bike; complete frame, fork, chain and pedals joining both wheel centres |
| 18 | Motorcycle | 2.15 x 1.70 | 2: 30% / 33% | blue and white | helmeted rider leaning forward | dirt bike; rear swingarm and front fork must reach both wheel centres |
| 19 | Quad ATV | 2.10 x 1.75 | 2: 30% / 30% | red and black | helmeted rider gripping the handlebar | sport quad bike with fenders over both wheels |
| 20 | Scooter | 1.85 x 1.65 | 2: 23% / 23% | coral pink and cream | rider in a half helmet | classic step-through scooter with a rounded body |
| 21 | Sled | 1.50 x 1.20 | no separate wheels | natural wood with red runners | cartoon rider in winter clothes, whole body and face visible | wooden snow sled with curved metal runners |
| 22 | Snowboard | 1.60 x 1.75 | no separate wheels | teal board, red jacket | snowboarder, head joined to body, boots strapped to the board | snowboarder in a crouched riding pose |
| 23 | Snowmobile | 3.00 x 1.50 | no separate wheels | red and black | helmeted rider seated | snowmobile with front ski and rear track, drawn as one piece |
| 24 | Toboggan | 2.20 x 1.25 | no separate wheels | warm yellow wood | rider sitting, legs forward under the curled front, face visible | classic curled-front wooden toboggan |
| 25 | Handcar | 2.20 x 1.80 | 2: 20% / 20% | yellow deck, red pivot, dark steel | railway worker holding the pump handle | railway pump trolley; lever solidly mounted on its post |
| 26 | Moon Rover | 3.10 x 2.20 | 2: 26% / 26% | white and silver with gold foil and cyan lights | astronaut seated | lunar rover with mesh wheels; the dish antenna sits on a solid mast |
| 27 | Shopping Cart | 1.15 x 1.60 | 2: 21% / 21% | chrome wire with red handle | cartoon rider in a helmet sitting inside, laughing | supermarket trolley, wheels slightly enlarged so they read on screen |

Wheels are listed from rear (left) to front (right).

## 6. Checklist before accepting an image
- [ ] Pure side view, facing right.
- [ ] Wheel count, size and position match the guide.
- [ ] Arches are cut-outs with a dark well; clear ground clearance.
- [ ] Wheels connect to the vehicle; no floating parts.
- [ ] Driver or rider is complete and natural.
- [ ] Transparent background, no shadow, no text, no logos.
- [ ] Body file matches the full file exactly, minus the wheels.
- [ ] Wheel file is a true circle, face-on, centred.
- [ ] Same style, outline weight and light direction as the approved Car.
- [ ] Still reads clearly when shrunk to about 300 pixels wide.

## 7. Prompts, one per vehicle

### 1. Car  (attach `guides/01_car.png`)
```
Vehicle 1: Car. Modern compact hatchback; the starter car.
Colour: bright green. Driver/rider: driver seen through the side window.
Real size 4.20 m long, 1.50 m tall. 2 wheels, diameter 15% / 15% of the length (rear to front). Match the attached guide.
Deliver 01_car_full.png first. After I approve it: 01_car_body.png and 01_car_wheel.png.
This is the style master for all other vehicles. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 2. Dune Buggy  (attach `guides/02_dune-buggy.png`)
```
Vehicle 2: Dune Buggy. Open tube-frame desert buggy, visible suspension arms and rear engine.
Colour: blue with grey roll cage. Driver/rider: helmeted driver, fully visible.
Real size 3.40 m long, 1.70 m tall. 2 wheels, diameter 25% / 21% of the length (rear to front). Match the attached guide.
Deliver 02_dune-buggy_full.png first. After I approve it: 02_dune-buggy_body.png, 02_dune-buggy_wheel_rear.png and 02_dune-buggy_wheel_front.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 3. Golf Cart  (attach `guides/03_golf-cart.png`)
```
Vehicle 3: Golf Cart. Four-post canopy golf cart, golf bag on the back.
Colour: white with green roof. Driver/rider: relaxed driver in a cap.
Real size 2.40 m long, 1.80 m tall. 2 wheels, diameter 19% / 19% of the length (rear to front). Match the attached guide.
Deliver 03_golf-cart_full.png first. After I approve it: 03_golf-cart_body.png and 03_golf-cart_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 4. Police Car  (attach `guides/04_police-car.png`)
```
Vehicle 4: Police Car. Generic police sedan; no real badges or city names.
Colour: black and white with a red/blue light bar. Driver/rider: officer driving.
Real size 4.90 m long, 1.65 m tall. 2 wheels, diameter 14% / 14% of the length (rear to front). Match the attached guide.
Deliver 04_police-car_full.png first. After I approve it: 04_police-car_body.png and 04_police-car_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 5. Race Car  (attach `guides/05_race-car.png`)
```
Vehicle 5: Race Car. Open-wheel formula car; wings joined to the body by solid supports.
Colour: deep blue with yellow accent. Driver/rider: driver helmet in the cockpit.
Real size 5.00 m long, 1.05 m tall. 2 wheels, diameter 14% / 13% of the length (rear to front). Match the attached guide.
Deliver 05_race-car_full.png first. After I approve it: 05_race-car_body.png, 05_race-car_wheel_rear.png and 05_race-car_wheel_front.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 6. Sports Car  (attach `guides/06_sports-car.png`)
```
Vehicle 6: Sports Car. Low two-door sports coupe with a small rear spoiler.
Colour: metallic purple. Driver/rider: driver seen through the window.
Real size 4.50 m long, 1.27 m tall. 2 wheels, diameter 15% / 15% of the length (rear to front). Match the attached guide.
Deliver 06_sports-car_full.png first. After I approve it: 06_sports-car_body.png and 06_sports-car_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 7. Taxi  (attach `guides/07_taxi.png`)
```
Vehicle 7: Taxi. Four-door taxi sedan with a plain roof sign (no text).
Colour: taxi yellow. Driver/rider: driver seen through the window.
Real size 4.80 m long, 1.65 m tall. 2 wheels, diameter 14% / 14% of the length (rear to front). Match the attached guide.
Deliver 07_taxi_full.png first. After I approve it: 07_taxi_body.png and 07_taxi_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 8. Tuk Tuk  (attach `guides/08_tuk-tuk.png`)
```
Vehicle 8: Tuk Tuk. Auto rickshaw: narrow pointed nose, single front wheel, open sides.
Colour: green with yellow canopy. Driver/rider: driver visible in the open cab.
Real size 2.65 m long, 1.75 m tall. 2 wheels, diameter 16% / 16% of the length (rear to front). Match the attached guide.
Deliver 08_tuk-tuk_full.png first. After I approve it: 08_tuk-tuk_body.png and 08_tuk-tuk_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 9. Bus  (attach `guides/09_bus.png`)
```
Vehicle 9: Bus. City bus with large windows and two doors.
Colour: teal and cream. Driver/rider: driver and a few passengers in the windows.
Real size 10.50 m long, 3.10 m tall. 2 wheels, diameter 10% / 10% of the length (rear to front). Match the attached guide.
Deliver 09_bus_full.png first. After I approve it: 09_bus_body.png and 09_bus_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 10. Camper  (attach `guides/10_camper.png`)
```
Vehicle 10: Camper. Retro camper van with roof rack.
Colour: cream over orange. Driver/rider: driver seen through the cab window.
Real size 5.40 m long, 2.50 m tall. 2 wheels, diameter 13% / 13% of the length (rear to front). Match the attached guide.
Deliver 10_camper_full.png first. After I approve it: 10_camper_body.png and 10_camper_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 11. Fire Truck  (attach `guides/11_fire-truck.png`)
```
Vehicle 11: Fire Truck. Fire engine with ladder firmly mounted on the roof, lockers, light bar.
Colour: fire red with chrome. Driver/rider: firefighter driving.
Real size 8.00 m long, 3.20 m tall. 2 wheels, diameter 13% / 13% of the length (rear to front). Match the attached guide.
Deliver 11_fire-truck_full.png first. After I approve it: 11_fire-truck_body.png and 11_fire-truck_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 12. Monster Truck  (attach `guides/12_monster-truck.png`)
```
Vehicle 12: Monster Truck. Pickup body lifted high on huge tyres; springs and axles clearly connect wheels to body.
Colour: orange with flame decal. Driver/rider: helmeted driver in the window.
Real size 5.20 m long, 3.20 m tall. 2 wheels, diameter 32% / 32% of the length (rear to front). Match the attached guide.
Deliver 12_monster-truck_full.png first. After I approve it: 12_monster-truck_body.png and 12_monster-truck_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 13. Pickup  (attach `guides/13_pickup.png`)
```
Vehicle 13: Pickup. Crew-cab pickup with an open bed.
Colour: royal blue. Driver/rider: driver seen through the window.
Real size 5.40 m long, 1.95 m tall. 2 wheels, diameter 15% / 15% of the length (rear to front). Match the attached guide.
Deliver 13_pickup_full.png first. After I approve it: 13_pickup_body.png and 13_pickup_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 14. Semi Truck  (attach `guides/14_semi-truck.png`)
```
Vehicle 14: Semi Truck. Tractor unit plus short box trailer drawn as one piece; two rear trailer wheels and one front cab wheel.
Colour: white trailer with blue stripe, blue cab. Driver/rider: driver in the cab.
Real size 11.00 m long, 3.80 m tall. 3 wheels, diameter 10% / 10% / 10% of the length (rear to front). Match the attached guide.
Deliver 14_semi-truck_full.png first. After I approve it: 14_semi-truck_body.png and 14_semi-truck_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 15. Tank  (attach `guides/15_tank.png`)
```
Vehicle 15: Tank. Friendly cartoon-proportioned tank; tracks with road wheels drawn as part of the body.
Colour: olive green. Driver/rider: commander head and shoulders out of the hatch.
Real size 6.80 m long, 2.40 m tall. No separate wheels (any wheels or tracks are painted as part of the vehicle). Match the attached guide.
This vehicle has no separate wheels. Deliver only 15_tank_full.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 16. Tractor  (attach `guides/16_tractor.png`)
```
Vehicle 16: Tractor. Farm tractor: very large rear wheel, smaller front wheel, exhaust stack.
Colour: leaf green with yellow wheel hubs. Driver/rider: farmer in a straw hat.
Real size 4.00 m long, 2.80 m tall. 2 wheels, diameter 42% / 24% of the length (rear to front). Match the attached guide.
Deliver 16_tractor_full.png first. After I approve it: 16_tractor_body.png, 16_tractor_wheel_rear.png and 16_tractor_wheel_front.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 17. Bicycle  (attach `guides/17_bicycle.png`)
```
Vehicle 17: Bicycle. Mountain bike; complete frame, fork, chain and pedals joining both wheel centres.
Colour: red frame. Driver/rider: cyclist with helmet, hands on bars, feet on pedals.
Real size 1.80 m long, 1.75 m tall. 2 wheels, diameter 38% / 38% of the length (rear to front). Match the attached guide.
Deliver 17_bicycle_full.png first. After I approve it: 17_bicycle_body.png and 17_bicycle_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 18. Motorcycle  (attach `guides/18_motorcycle.png`)
```
Vehicle 18: Motorcycle. Dirt bike; rear swingarm and front fork must reach both wheel centres.
Colour: blue and white. Driver/rider: helmeted rider leaning forward.
Real size 2.15 m long, 1.70 m tall. 2 wheels, diameter 30% / 33% of the length (rear to front). Match the attached guide.
Deliver 18_motorcycle_full.png first. After I approve it: 18_motorcycle_body.png, 18_motorcycle_wheel_rear.png and 18_motorcycle_wheel_front.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 19. Quad ATV  (attach `guides/19_quad-atv.png`)
```
Vehicle 19: Quad ATV. Sport quad bike with fenders over both wheels.
Colour: red and black. Driver/rider: helmeted rider gripping the handlebar.
Real size 2.10 m long, 1.75 m tall. 2 wheels, diameter 30% / 30% of the length (rear to front). Match the attached guide.
Deliver 19_quad-atv_full.png first. After I approve it: 19_quad-atv_body.png and 19_quad-atv_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 20. Scooter  (attach `guides/20_scooter.png`)
```
Vehicle 20: Scooter. Classic step-through scooter with a rounded body.
Colour: coral pink and cream. Driver/rider: rider in a half helmet.
Real size 1.85 m long, 1.65 m tall. 2 wheels, diameter 23% / 23% of the length (rear to front). Match the attached guide.
Deliver 20_scooter_full.png first. After I approve it: 20_scooter_body.png and 20_scooter_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 21. Sled  (attach `guides/21_sled.png`)
```
Vehicle 21: Sled. Wooden snow sled with curved metal runners.
Colour: natural wood with red runners. Driver/rider: cartoon rider in winter clothes, whole body and face visible.
Real size 1.50 m long, 1.20 m tall. No separate wheels (any wheels or tracks are painted as part of the vehicle). Match the attached guide.
This vehicle has no separate wheels. Deliver only 21_sled_full.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 22. Snowboard  (attach `guides/22_snowboard.png`)
```
Vehicle 22: Snowboard. Snowboarder in a crouched riding pose.
Colour: teal board, red jacket. Driver/rider: snowboarder, head joined to body, boots strapped to the board.
Real size 1.60 m long, 1.75 m tall. No separate wheels (any wheels or tracks are painted as part of the vehicle). Match the attached guide.
This vehicle has no separate wheels. Deliver only 22_snowboard_full.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 23. Snowmobile  (attach `guides/23_snowmobile.png`)
```
Vehicle 23: Snowmobile. Snowmobile with front ski and rear track, drawn as one piece.
Colour: red and black. Driver/rider: helmeted rider seated.
Real size 3.00 m long, 1.50 m tall. No separate wheels (any wheels or tracks are painted as part of the vehicle). Match the attached guide.
This vehicle has no separate wheels. Deliver only 23_snowmobile_full.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 24. Toboggan  (attach `guides/24_toboggan.png`)
```
Vehicle 24: Toboggan. Classic curled-front wooden toboggan.
Colour: warm yellow wood. Driver/rider: rider sitting, legs forward under the curled front, face visible.
Real size 2.20 m long, 1.25 m tall. No separate wheels (any wheels or tracks are painted as part of the vehicle). Match the attached guide.
This vehicle has no separate wheels. Deliver only 24_toboggan_full.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 25. Handcar  (attach `guides/25_handcar.png`)
```
Vehicle 25: Handcar. Railway pump trolley; lever solidly mounted on its post.
Colour: yellow deck, red pivot, dark steel. Driver/rider: railway worker holding the pump handle.
Real size 2.20 m long, 1.80 m tall. 2 wheels, diameter 20% / 20% of the length (rear to front). Match the attached guide.
Deliver 25_handcar_full.png first. After I approve it: 25_handcar_body.png and 25_handcar_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 26. Moon Rover  (attach `guides/26_moon-rover.png`)
```
Vehicle 26: Moon Rover. Lunar rover with mesh wheels; the dish antenna sits on a solid mast.
Colour: white and silver with gold foil and cyan lights. Driver/rider: astronaut seated.
Real size 3.10 m long, 2.20 m tall. 2 wheels, diameter 26% / 26% of the length (rear to front). Match the attached guide.
Deliver 26_moon-rover_full.png first. After I approve it: 26_moon-rover_body.png and 26_moon-rover_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

### 27. Shopping Cart  (attach `guides/27_shopping-cart.png`)
```
Vehicle 27: Shopping Cart. Supermarket trolley, wheels slightly enlarged so they read on screen.
Colour: chrome wire with red handle. Driver/rider: cartoon rider in a helmet sitting inside, laughing.
Real size 1.15 m long, 1.60 m tall. 2 wheels, diameter 21% / 21% of the length (rear to front). Match the attached guide.
Deliver 27_shopping-cart_full.png first. After I approve it: 27_shopping-cart_body.png and 27_shopping-cart_wheel.png.
Same style as the approved Car. Side view facing right, transparent background, no ground shadow, no text or logos.
```

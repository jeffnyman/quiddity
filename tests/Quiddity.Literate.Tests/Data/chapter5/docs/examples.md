Example: *** 3 AM
Location: New actions
RecipeLocation: Liquids
Index: SHAKE command
Description: A shake command which agitates soda and makes items thump around in boxes.
For: Z-Machine

^^{actions: defining new actions} ^^{defining: actions} ^^{understanding: verbs}

	{*}"3 AM"
	
	Understand "shake [something preferably held]" as shaking.
	
	Shaking is an action applying to one carried thing.
	
	Carry out shaking:
		say "Nothing results of your shaking [the noun]."
	
	Instead of shaking a closed container when something is in the noun:
		say "Something rattles inside [the noun]."
	
	Instead of shaking a closed transparent container when something is in the noun:
		say "Inside [the noun] there are banging noises produced by [the list of things contained by the noun]."
	
	Instead of shaking an open container which contains something:
		say "[The list of things contained by the noun] might fly out."
	
	The Wawa is a room. "A convenience store, if you like to call it that, vending the usual assortment of chips, donuts, soda, and beer. There is something of a line at the sandwich counter."
	
	The box of enrobed cakes is in the Wawa. "A box of Tastykake Enrobed Cakes has fallen off its shelf." The description is "'Enrobed Cakes' is a fancy term for 'strange sponge-like baked good, covered in a thin shell of waxy chocolate'. They are addictive, but not in a way that lets you respect yourself in the morning." The box is a closed openable container. In the box is a cake.
	
	Instead of opening the box, say "The Wawa clerks frown on the consumption of unpurchased foodstuffs."
	
	The can of root beer is a closed openable container carried by the player. The can of root beer is either agitated or calm.

Because the can of root beer should have some reactions to having been shaken later in the game, we need to borrow a few ideas from the chapter on [Time]:

	{**}Instead of shaking the can of root beer:
		the can calms down in five turns from now;
		say "You give the can a good hard shake.";
		now the can is agitated.
	
	Instead of listening to the can: say "It sounds [if agitated]fizzy[otherwise]calm[end if]!"
	
	At the time when the can calms down:
		now the can is calm.
	
	The sticky mess is fixed in place. "There is a sticky mess on the ground."
	
	Instead of opening the agitated can of root beer:
		now the can of root beer is nowhere;
		now the sticky mess is in the location;
		say "You open the can and fizzing sweet soda goes absolutely everywhere."
	
	Instead of opening the calm can of root beer when the can has been agitated:
		now the can of root beer is nowhere;
		say "The root beer is disappointingly flat. That's what you get for shaking it up!"
	
	Test me with "get box / shake box / open box / shake box / listen to can / shake can / listen to can / wait / wait / wait / wait / wait / listen to can / open can".


Example: ** AARP-Gnosis
Location: New activities
RecipeLocation: Reading Matter
Index: Encyclopedia set
Description: An Encyclopedia set which treats volumes in the same place as a single object, but can also be split up.
For: Z-Machine

^^{activities: defining} ^^{defining: activities}

Suppose we have a complete Encyclopedia in our game. The player is allowed to pick up the whole set (there must not be too many volumes), but also to do things with individual volumes, and indeed to scatter these volumes all over the place. Putting a volume back in the same place as the rest of the Encyclopedia should, however, restore it to the collective. We will start out by defining general rules for collectives like this:

	{*}"AARP-Gnosis"
	
	Fitting relates various things to one thing (called the home). The verb to fit means the fitting relation. Definition: a thing is missing if it is not part of the home of it.
	
	A collective is a kind of thing.
	
	Before doing something to something which is part of a collective:
		let space be the holder of the home of the noun;
		move the noun to the space.
	
	Instead of examining a collective:
		say "[The noun] consists of [the list of things which are part of the noun]."

Now the real work begins. One reason to make this an activity is that we might easily want to override it for specific objects; for instance, the generic collecting activity here would not deal properly with collectives of clothing where some items might be worn and others not. In that case, we would want to write another, more specific `collecting` activity to handle the complexities of fashion.

	{**}Collecting something is an activity.
	
	Every turn:
		repeat with item running through collectives:
			carry out the collecting activity with the item.
	
	To remove (item - a thing) when empty:
		let space be the holder of the item;
		if the number of things which are part of the item is 0:
			now the item is nowhere;
		if the number of things which are part of the item is 1:
			let the last thing be a random thing which is part of the item;
			move the last thing to the space;
			now the item is nowhere.
	
	Before collecting a thing (called the item):
		remove item when empty;
		let space be the holder of the item;
		if space is not a thing and space is not a room:
			if something (called the other space) contains at least two things which fit the item, move item to the other space;
			if a room (called the other space) contains at least two things which fit the item, move item to the other space;
			if someone (called the owner) carries at least two things which fit the item, move item to the owner.
	
	Rule for collecting a thing (called the item):
		let space be the holder of the item;
		if space is a thing or space is a room:
			repeat with component running through things held by the space:
				if the component fits the item, now the component is part of the item;
			remove item when empty.

And now for a cheerful scenario:

	{**}The Boise Memorial Library is a room. "A concrete box of a room, roughly eight feet by fourteen, which contains all the fallout shelter has to offer by way of entertainment. Someone with a grim sense of humor has tacked a READ! literacy poster to the door, as though there were anything else to do while you await the calming of the Geiger counters." The shelf is a supporter in the Library. "A battered utility shelf stands against the south wall."
	
	The New Idahoan Encyclopedia Set is a collective. Volume A-Aalto fits the Encyclopedia. It is part of the Set. Volume AAM-Aardvark fits the Encyclopedia. It is part of the Set. Volume Aarhus-Aaron fits the Encyclopedia. It is part of the Set. Volume AARP-Gnosis fits the Encyclopedia. It is part of the Set. Volume Gnu-Zygote fits the Encyclopedia. It is part of the Set. The Set is on the shelf.

Let's have the Encyclopedia describe itself differently depending on whether it's all in one place:

	{**}After printing the name of the Set when something missing fits the Set:
		say " (missing [a list of missing things which fit the Set])"
	
	Before printing the name of the Set when the number of missing things which fit the set is 0:
		say "complete ".
	
	Test me with "get aarhus-aaron / look / inventory / get aam-aardvark / look / get gnu-zygote / look / get aarp-gnosis / look / inventory / drop set / look / get set / get a-aalto / inventory".


Example: **** A Day For Fresh Sushi
Location: Repeated actions
RecipeLocation: Reactive Characters
Index: Person who comments on the player's every action
Description: A complete story by Emily Short, called "A Day for Fresh Sushi", rewritten using Inform 7. Noteworthy is the snarky commenter who remarks on everything the player does, but only the first time each action is performed.
For: Z-Machine

^^{characters (people): reacting to the player's actions}

The following is an almost-completely-faithful rewrite of Emily Short's _A Day for Fresh Sushi_, which was originally written using the (very different) Inform 6 programming language. The – let us be honest and call it a gimmick – of this game is the evil fish, who has some unpleasant remark to offer on pretty much every action. But the effect would wear off fast if he repeated himself, so these comments need to be single-use only.

Inform 7's repeated action syntax makes it much tidier to write the same scenario, so:

	{*}"A Day For Fresh Sushi" by Emily Short.
	
	Use scoring.
	
	The story headline is "Your basic surreal gay fish romance".
	
	The Studio is a room. "[if visited]Decorated with Britney's signature flair. It was her innate sense of style that first made you forgive her that ludicrous name. And here it is displayed to the fullest: deep-hued drapes on the walls, the windows flung open with their stunning view of old Vienna, the faint smell of coffee that clings to everything. Her easel stands over by the windows, where the light is brightest.[otherwise]This is Britney's studio. You haven't been around here for a while, because of how busy you've been with work, and she's made a few changes -- the aquarium in the corner, for instance. But it still brings back a certain emotional sweetness from the days when you had just met for the first time... when you used to spend hours on the sofa...
	
	You shake your head. No time for fantasy. Must feed fish.[end if]"
	
	Instead of smelling the Studio:
		say "The evil fish notices you sniffing the air. 'Vanilla Raspberry Roast,' it remarks. 'You really miss her, don't you.'
	
	You glance over, startled, but the fish's mouth is open in a piscine equivalent of a laugh. You stifle the urge to skewer the thing..."
	
	Instead of jumping:
		say "'Er,' says the fish. 'Does that, like, EVER help??'"
	
	Instead of going nowhere:
		say "You can't leave until you've fed the fish. Otherwise, he'll complain, and you will never hear the end of it."
	
	The cabinet is an openable closed container in the Studio. It is fixed in place. "A huge cabinet, in the guise of an armoire, stands between the windows." The description is "Large, and with a bit of an Art Nouveau theme going on in the shape of the doors." Understand "armoire" as the cabinet.
	
	Instead of looking under the cabinet for the first time:
		say "'Dustbunnies,' predicts the fish, with telling accuracy. It executes what for all the world looks like a fishy shudder. 'Lemme tell you, one time I accidentally flopped outta the tank, and I was TWO HOURS on the floor with those things STARING ME IN THE NOSE. It was frightening.'"
	
	After opening the cabinet for the first time:
		say "'There ya go,' says the fish. 'The girl is getting WARMER.'"
	
	After closing the cabinet for the first time:
		if the fish food is not found, say "'Ooh, what do you think, Bob? I think we're going to have to dock the girl a few points. HAVE ANOTHER LOOK, sweetcakes, there's a doll.'"
	
	The cabinet contains some paints and some cloths. The description of the paints is "A bunch of tubes of oil paint, most of them in some state of grunginess, some with the tops twisted partway off."
	
	After taking the paints for the first time:
		say "'Boy,' says the fish, apparently to himself, 'I sure hope that's some food she's finding for me in there. You know, the yummy food in the ORANGE CAN.'"
	
	After examining the paints for the first time:
		say "'Tons of useful stuff in there,' hollers in the fish, in a syncopated burble."
	
	The description of the cloths is "Various colors of drapery that Britney uses to set up backgrounds and clothe her models. She does a lot of portraiture, so this comes in handy. It's all a big messy wad at the moment. Organized is not her middle name." Understand "drapery" or "cloth" as the cloths. The indefinite article of the cloths is "a heap of". [see 3.17]
	
	Instead of searching or looking under the cloths for the first time:
		now the player is carrying the fish food;
		now the fish food is found;
		say "Poking around the cloths reveals -- ha HA! -- a vehemently orange can of fish food."
	
	Instead of showing the cloths to the fish:
		say "'What are you, some kind of sadist? I don't want to see a bunch of cloths! What kind of f'ing good, 'scuse my French, is that supposed to do me? I don't even wear pants for God's sake!'
	
	He really looks upset. You start wondering whether apoplexy is an ailment common to fish."
	
	After examining cloths for the first time:
		say "'Whatcha looking at? I can't see through the doors, you know.'"
	
	There is a can of fish food. Understand "canister" as the can. The description is "A vehemently orange canister of fish food." The fish food can be found or hidden. The fish food is hidden.
	
	Instead of giving the can to the fish:
		say "'I don't want the whole can, GeniusChyk. Just feed me and we'll ALL be happy, 'kay?"
	
	Instead of showing the can to the fish:
		say "'That's the ticket, sweetie! Bring it on.'"
	
	Instead of opening the can:
		say "'Oh, for--!' The evil fish breaks out in exasperation and hives. 'Screw the screwing around with the screwtop. SHE never has to do that.'
	
	'Well, SHE is not here,' you reply. 'What do you suggest?'
	
	'>FEED FISH<' says the fish promptly, making fishy faces and pointing at you with his fin. 'Simplicity. Try it.'"
	
	Instead of inserting the can into something:
		say "'HelLLLOOO,' screams the fish. 'Whatever happened to FEEDING MEEE?'"
	
	The easel is a supporter in the Studio. It is scenery. On the easel is a painting. Understand "portrait" or "image" as the painting.
	
	The description of the painting is "Only partway finished, but you can tell what it is: Britney's mother. You only met the old woman once, before she faded out of existence in a little hospice in Salzburg.
	
	In the picture, her hands are grasping tightly at a small grey bottle, the pills to which she became addicted in her old age, and strange, gargoyle-like forms clutch at her arms and whisper in her ears.
	
	But the disturbing thing, the truly awful thing, is the small figure of Britney herself, down in the corner, unmistakable: she is walking away. Her back turned.
	
	You thought she'd finally talked this out, but evidently not. Still feels guilty for leaving. You only barely stop yourself from tracing, with your finger, those tiny slumped shoulders..."
	
	Instead of taking the painting, say "No, you'd better leave it. It'd freak her out if you moved it."
	
	Before examining the painting for the first time:
		say "A ferocious banging from the aquarium attracts your attention as you go to look at the painting. 'Hey!' screams the fish. 'She doesn't like strangers looking at her paintings before they're DOONNNE!'
	
	'Shut up, you,' you reply casually. 'I'm not a stranger.' But the fish puts you off a little bit, and your heart is already in your mouth before you see the painting itself...".
	
	Instead of examining the painting more than once:
		say "Once is really enough. It's pretty much embedded in your consciousness now."
	
	After doing something to the painting:
		say "'So what's it of?' asks the fish, as you turn away. 'She never asks if I want to see them, you know?'
	
	'Her mother,' you respond without thinking.
	
	'Yeah? Man. I never knew my mother. Eggs, that's the way to go.'"
	
	The window is scenery in the Studio. The window can be openable. The window can be open. It is openable and closed. Understand "windows" as the window. The description of the window is "[if open]Through the windows you get a lovely view of the street outside. At the moment, the glass is thrown open, and a light breeze is blowing through.[otherwise]Through the windows, you get a lovely view of the street outside -- the little fountain on the corner, the slightly dilapidated but nonetheless magnificent Jugendstil architecture of the facing building. The glass itself is shut, however.[end if]"
	
	After opening the window for the first time:
		say "'Thank god some air,' says the fish. 'Man, it was getting hard to breathe in here.' Two beats pass. 'Oh wait.'"
	
	The table is scenery in the Studio. On the table is a vase. The vase is an open container. It is not openable.
	
	The description of the table is "A monstrosity of poor taste and bad design: made of some heavy, French-empire sort of wood, with a single pillar for a central leg, carved in the image of Poseidon surrounded by nymphs. It's all scaley, and whenever you sit down, the trident has a tendency to stab you in the knee. But Britney assures you it's worth a fortune." The description of the vase is "A huge vase -- what you saw once described in a Regency romance as an epergne, maybe -- something so big that it would block someone sitting at the table from seeing anyone else also sitting at the table. But it does function nicely as a receptacle for hugeass bouquets of flowers."
	
	Instead of looking under the table for the first time:
		say "'You're not going to find anything down there,' whines the fish. 'I mean, c'mon. It's the fricking floor. Please tell me you can see that. I can see that. I'm a myopic fish in a tank ten feet away and I can tell you there is nothing there but floor.'"
	
	After examining the table:
		say "'That there is MY PA,' says the fish, pointing at the scaley triton figure with one fin."
	
	Instead of inserting something which is not the bouquet into the vase:
	say "'Okay, so, what were you, raised in a barn? Normal folks like to use that for flowers. Or so I've observed.'"
	
	After inserting the bouquet into the vase for the first time:
		say "You settle the flowers into the vase and arrange them so that they look sprightly.
	
	'Oooh,' says the fish. 'No one ever changes the plant life in HERE. It's the same seaw--'
	
	'Cut me a break and cork it,' you reply tartly."
	
	The player is carrying a telegram, a bouquet, and a lingerie bag. The player is wearing a chef hat.
	
	The description of the telegram is "A telegram, apparently. And dated three days ago. [fixed letter spacing]TRIUMPH OURS STOP BACK SOON STOP BE SURE TO FEED FISH STOP[variable letter spacing]". [For printing options see 4.13.] Understand "yellow paper" as the telegram.
	
	After examining the telegram for the first time:
		say "'So,' blubs the evil fish. 'How about it? Little food over here?'"
	
	After examining the telegram:
		choose a random row in the Table of Insulting Fish Comments;
		say "[comment entry][paragraph break]".
	
	Table of Insulting Fish Comments
	comment
	"'Yeah, yeah,' says the fish. 'You having some trouble with the message, there? Confused? Something I could clear up for you?'"
	"'Oookay, genius kid has some troubles in the reading comprehension department.' The fish taps his head meaningfully against the side of the tank. 'I'm so hungry I could eat my way out, you get my meaning?'"
	"'I'll translate for you,' screams the fish in toothy fury. 'It says GIVE FOOD TO FISH!! How much more HELP do you NEED???"
	
	The description of the chef hat is "A big white chef hat of the kind worn by chefs. In this case, you. Just goes to show what a hurry you were in on the way out of the restaurant." Understand "big" or "white" or "chefs" or "chef's" as the chef hat. [Inform knows that this is clothing because the player starts out wearing it, so there's no need to say so separately.]
	
	The aquarium is a transparent open container in the Studio. It is not openable. "In one corner of the room, a large aquarium bubbles in menacing fashion." The description of the aquarium is "A very roomy aquarium, large enough to hold quite a variety of colorful sealife -- if any yet survived." Understand "tank" as the aquarium.
	
	The aquarium contains some gravel and some seaweed. Understand "little rocks" as the gravel. Understand "weed" as the seaweed. The description of the gravel is "A lot of very small grey rocks." The description of the seaweed is "Fake plastic seaweed of the kind generally bought in stores for exactly this purpose."
	
	The examine containers rule does nothing when examining the aquarium.
	
	After examining the gravel for the first time:
		say "The fish notices your gaze; makes a pathetic mime of trying to find little flakes of remaining food amongst the gravel."
	
	After examining the seaweed for the first time:
		say "'Nice, hunh?' blubs the fish, taking a stabbing bite out of one just by way of demonstration. 'Look so good I could eat it.'"
	
	The aquarium contains an animal called an evil fish. The description of the fish is "Even if you had had no prior experience with him, you would be able to see at a glance that this is an evil fish. From his sharkish nose to his razor fins, every inch of his compact body exudes hatred and danger."
	
	Instead of taking the evil fish:
		say "The fish swims adroitly out of range of your bare hand. 'Hey,' he says, and the bubbles of his breath brush against your fingers. 'Count yourself lucky I don't bite you right now, you stinking mammal.'"
	
	Instead of attacking the evil fish:
		say "Oh, it's tempting. But it would get you in a world of hurt later on."
	
	Instead of kissing the evil fish:
		say "You're saving all your lovin for someone a lot cuddlier."
	
	After examining the evil fish for the first time:
		say "The fish glares at you, as though to underline this point."
	
	After examining the evil fish for the second time:
		say "'If you're looking for signs of malnutrition,' says the fish, 'LOOK NO FURTHER!!' And it sucks in its gills until you can see its ribcage."
	
	An every turn rule:
		choose a random row in the Table of Fish Banter;
		say "[comment entry][paragraph break]".
	
	Table of Fish Banter
	comment	used
	"'Hey, nice SKIN TONE,' shouts the evil fish. His words reach you in a spitting gurgle of aquarium water. 'You gone over to a pure eggplant diet these days?'"	0
	"The evil fish is floating belly up! ...oh, curse. He was toying with you. As soon as he sees you looking, he goes back to swimming around."	0
	"The evil fish darts to the bottom of the tank and moves the gravel around with his nose."	0
	"The evil fish is swimming around the tank in lazy circles."	0
	"The evil fish begins to butt his pointy nose against the glass walls of the tank."	0
	
	The description of the bouquet is "Okay, so it's silly and sentimental and no doubt a waste of money, of which there is never really enough, but: you miss her. You've missed her since ten seconds after she stepped aboard the shuttle to Luna Prime, and when you saw these -- her favorites, pure golden tulips like springtime -- you had to have them." Understand "flowers" or "tulip" or "tulips" as the bouquet.
	
	After examining the bouquet for the first time:
		say "'Oh, you shouldn't have,' says the fish. 'For me??'	You just respond with a livid glare."
	
		Instead of smelling the bouquet for the first time:
			say "'Mmm-mm,' says the fish. 'Damn, I sure wish I had olfactory abilities. Hey, if I did, I might be even better at noticing the presence or absence of FOOD.'"
	
		The description of the lingerie bag is "You grant yourself the satisfaction of a little peek inside. You went with a pale, silky ivory this time -- it has that kind of sophisticated innocence, and it goes well with the purple of your skin. A small smirk of anticipation crosses your lips."
	
		After examining the lingerie bag for the first time:
			say "'What's in THERE?' asks the fish. 'Didja bring me take-out? I don't mind Chinese. They eat a lot of carp, but what do I care? I'm not a carp. Live and let live is what I s--'
	
	'It's NOT take-out.' You stare the fish down and for once he actually backstrokes a stroke or two. 'It's PRIVATE.'"
	
	After examining the lingerie bag for the second time:
		say "'If it's not take-out, I don't see the relevance!' shouts the fish. 'Food is what you want in this situation. Food for MEEEE.'"
	
	Understand the command "feed" as something new.
	
	Understand "feed [something]" as feeding.
	
	Feeding is an action applying to one visible thing.
	
	Check feeding:
		if the noun is not the evil fish, say "That doesn't make much sense." instead;
		if the player is not carrying the fish food, say "You need the fish food first." instead.
	
	Carry out feeding:
		increment the score;
		say "Triumphantly, you dump the remaining contents of the canister of fish food into the tank. It floats on the surface like scum, but the fish for once stops jawing and starts eating. Like a normal fish. Blub, blub.[paragraph break]";
		say  "[bold type]  *** TWO HOURS LATER ***[roman type][paragraph break]'So,' Britney says, tucking a strand of hair behind your ear, 'where shall we go for dinner? Since I made the big bucks on this trip, it's my treat. Anywhere you like.'[paragraph break]'I've had a hankering all day,' you admit, as the two of you turn from the shuttle platform and head toward the bank of taxis. 'I could really go for some sashimi right now.'";
		end the story finally.
	
	Before feeding the fish food:
		try feeding the evil fish instead.
	
	When play begins:
		say "You're on the run. You've got a million errands to do -- your apartment to get cleaned up, the fish to feed, lingerie to buy, Britney's shuttle to meet-- [paragraph break]The fish. You almost forgot. And it's in the studio, halfway across town from anywhere else you have to do. Oh well, you'll just zip over, take care of it, and hop back on the El. This'll be over in no time.[paragraph break]Don't you just hate days where you wake up the wrong color?[paragraph break]".
	
	The maximum score is 1.
	
	Test me with "x fish / g / kiss fish / x aquarium / x gravel / x seaweed / i / x telegram / x bouquet / smell bouquet / x lingerie / g / x hat / x window / open window / x painting / g / x cabinet / open cabinet / x cloths / search cloths / open food / feed fish".


Example: ** A&E
Location: Going from, going to
RecipeLocation: Map
Index: Region off-limits to a player without VIP pass
Description: Using regions to block access to an entire area when the player does not carry a pass, regardless of which entrance they use.
For: Z-Machine

^^{regions+kind+: preventing entry} ^^{going+action+: going to+action+} ^^{going+action+: preventing movement}

Rules about going to regions make it easy to exclude the player from a large portion of the map, even if there are many connecting paths to the region. For instance, in this story it would be annoying to have to write a rule about all four exits by which the player could reach the film set area:

	{*}"A&E"
	
	Winding Street is a room. Winding Street is west of Duck Pond. Sloping Street is north of Winding Street, northwest of Duck Pond, west of Stately Lawn, and southwest of Stately Home. Stately Lawn is north of Duck Pond. Stately Home is north of Stately Lawn.
	
	Film Set is a region. Duck Pond, Stately Lawn, and Stately Home are in Film Set.
	
	Instead of going to Film Set when the player does not carry the VIP Pass: say "A burly studio guard materializes in your path, convincing you that you would prefer to be elsewhere."
	
	The VIP Pass is in the garbage can. The garbage can is in Sloping Street.
	
	After going to the Film Set:
		say "Success! At last you are inside the set of 'Prouder and More Prejudiced'. Next step: locating Mr Firth.";
		end the story finally.
	
	Test me with "e / n / e / get pass / e".


Example: *** A Haughty Spirit
Location: Phrases to decide other things
RecipeLocation: Windows
Index: Windows in high places
Description: Windows overlooking lower spaces which will prevent the player from climbing through if the lower space is too far below.
For: Z-Machine

^^{best route: to measure altitude} ^^{distance: measuring altitude along (best route)+sourcepart+}

Suppose we have a game in which the player can climb through windows which overlook rooms below. We want them to be allowed to climb out windows to reach a room on the same level or at most one level lower than the one they're on; otherwise, they should get a refusal, saying that they would break their neck.

To figure out the height distance between the start room and the destination room, we might have a repeat loop look at all the directions one has to follow along the "best route" path between the two rooms, and record any ups and downs; then subtract the number of "up" steps from the number of "down" steps, and report what remains.

	{*}"A Haughty Spirit"
	
	To decide what number is the distance (first place - a room) rises above (second place - a room):
		let the total distance be the number of moves from the first place to the second place;
		if the total distance is less than 1, decide on 0;
		let count of down moves be 0;
		let count of up moves be 0;
		let next place be the first place;
		repeat with counter running from 1 to the total distance:
			let the way be the best route from the next place to the second place;
			if the way is down, let count of down moves be the count of down moves plus 1;
			if the way is up, let the count of up moves be the count of up moves plus 1;
			let next place be the room the way from next place;
		let the decision be the count of down moves minus the count of up moves;
		decide on the decision.

Now we just have to create windows and some action rules for interacting with them...

	{**}A window is a kind of thing. A window is always fixed in place. A window can be open or closed. A window is usually closed. A window can be openable or unopenable. A window is usually openable.
	
	Understand "climb through [something]" as entering. Understand "jump through/out [something]" as entering.
	
	Before entering a closed window:
		say "[The noun] would have to be opened first." instead.
	
	Instead of entering a window:
		if the noun overlooks a room (called the far side):
			let fall be the distance the location rises above the far side;
			if fall is greater than 1, say "You'd break your neck." instead;
			say "You tumble into [the far side].";
			move the player to the far side;
		otherwise:
			say "There's nowhere to go."
	
	Instead of examining a window:
		say "[The noun] [if the noun is open]opens over[otherwise]gives a view of[end if] [the list of rooms overlooked by the noun]."

Here we must anticipate a little from the chapter on [Relations], and provide ourselves with a way of keeping track of how windows and rooms relate to one another:

	{**}Overlooking relates various windows to various rooms. The verb to overlook means the overlooking relation. The initial appearance of a window is usually "[The item described] overlooks [the list of rooms overlooked by the item described]."
	
	The Square Keep is above the Winding Staircase. The Winding Staircase is above the Motte. A crown and a broken sword are in the Motte. The Bailey is west of the Motte.
	
	The long window is in the Keep. The long window overlooks the Bailey and the Motte. The narrow window is in the Winding Staircase. The narrow window overlooks the Bailey.
	
	Test me with "jump through window / open window / jump through window / d / x narrow window / open window / climb through window / e / up / down".

We could then add rules to allow the player to look through windows and see things in the rooms below, but that would require more material from later chapters.


Example: *** A Humble Wayside Flower
Location: Relations which express conditions
RecipeLocation: Getting Acquainted
Index: People introduced by relative
Description: Relations track the relationships between one character and another. Whenever the player meets a relative of someone they already know, they receive a brief introduction.
For: Z-Machine

^^{characters (people): tracking their relationships}

First we define the relationships we choose to acknowledge:

	{*}"A Humble Wayside Flower"
	
	Marriage relates one person to another (called the spouse). The verb to be married to means the marriage relation.
	
	Fatherhood relates one person (called father) to various people. The verb to engender means the fatherhood relation.

For brevity, we will ignore the existence of mothers. It is a sad world.

	{**}Siblinghood relates a person (called A) to a person (called B) when a person who engenders A engenders B. The verb to be sibling to means the siblinghood relation.
	
	Family relates a person (called A) to a person (called B) when A is married to B or A engenders B or B engenders A or A is sibling to B. The verb to be related to means the family relation.
	
	A person can be known or unknown. After printing the name of an unknown person (called the alien):
		if a known person (called the contact) is related to the alien:
			say " ([relation between alien and contact] of [the contact])";
			now the alien is known;
			rule succeeds.
	
	To say relation between (first party - a person) and (second party - a person):
		if the first party is married to the second party:
			if the first party is female, say "wife";
			otherwise say "husband";
			rule succeeds;
		if the first party is sibling to the second party:
			if the first party is female, say "sister";
			otherwise say "brother";
			rule succeeds;
		if the first party engenders the second party:
			say "father";
			rule succeeds;
		if the second party is the father of the first party:
			if the first party is female, say "daughter";
			otherwise say "son";
			rule succeeds.
	
	Pere Blanchard's Hut is a room. Percival Blakeney is a known man in the Hut. Marguerite is a woman in the Hut. Percival is married to Marguerite. Outside from the Hut is the Garden. Louise is a woman in the Garden. The Road to Paris is west of the Garden. Armand St Just is a man in the Road. Louise is married to Armand. Monsieur St Just is a man. He engenders Armand and Marguerite.
	
	Test me with "out / west / east / west".

Monsieur St Just never appears on the scene in this piece, but if we did put him somewhere the player could find him, he, too, would be properly introduced.


Example: *** A point for never saving the game
Location: Out of world actions
RecipeLocation: Saving and Undoing
Index: A point for never saving the game
Description: In some of the late 1970s cave-crawl adventure games, an elaborate scoring system might still leave the player perplexed as to why an apparently perfect play-through resulted in a score which was still one point short of the supposed maximum. Why only 349 out of 350? The answer varied, but sometimes the last point was earned by never saving the game - in other words by playing it right through with nothing to guard against mistakes (except perhaps ``UNDO`` for the last command), and in one long session.
For: Untestable

^^{saving the game: reward for never saving}

Here is one way to score this point with Inform:

	Check saving the game for the first time: decrement the score.

That has the right effect, but it just isn't sneaky enough. Instead let us quietly keep track of how many times the player saves:

	Check saving the game: increment the number of saves.
	When play ends: if the number of saves is 0, increment the score.

Sneakier, certainly, but now we could get the bonus even if the game ends earlier on, so finally:

	When play ends: if the number of saves is 0 and the score is 349, increment the score.


Example: *** A View of Green Hills
Location: Adjacent rooms and routes through the map
RecipeLocation: Continuous Spaces and The Outdoors
Index: LOOK [direction] command
Description: A ``LOOK`` [direction] command which allows the player to see descriptions of the nearby landscape.
For: Z-Machine

^^{looking+action+: in a direction}

Suppose a game in which the player is wandering an open landscape with long vistas, allowing them to ``LOOK`` in some direction, or even look at an adjacent location.

	{*}"A View of Green Hills"
	
	Corinth is a room. Athens is east of Corinth. Epidaurus is southeast of Corinth and east of Mycenae. Mycenae is south of Corinth. Olympia is west of Mycenae. Argos is south of Mycenae. Thebes is northwest of Athens. Pylos is south of Olympia. Sparta is east of Pylos and south of Argos. Delphi is northwest of Thebes.
	
	Understand "look [direction]" as facing.
	
	Facing is an action applying to one visible thing.
	
	Carry out facing:
		let the viewed item be the room noun from the location;
		if the viewed item is not a room, say "You can't see anything promising that way." instead;
		try looking toward the viewed item.

In rules about action handling, `noun` refers to the first object that the player has mentioned in their command, so if the player typed ``LOOK WEST``, `let the viewed item be the room noun from the location` would be processed as `let the viewed item be the room west from the location`, and so on.

We can at need override the default behaviour, if it is not going to be appropriate for the player to see the next room over. There is only sky above at any time, so...

	{**}Instead of facing up:
		say "Above you is bright sky."
	
	Understand "look toward [any adjacent room]" as looking toward. Understand "examine [any adjacent room]" as looking toward.
	
	Looking toward is an action applying to one visible thing.
	
	Carry out looking toward:
		say "You make out [the noun] that way."

This design allows us to create descriptions for rooms (as seen from the outside) which will work regardless of where we're looking from. For instance:

	{**}Instead of looking toward Athens:
		say "Even from here you can make out the silhouette of the Acropolis."
	
	Test me with "look north / look south / look up / look east / east / look west".


Example: * About Inform's regular expression support
Location: Regular expression matching
RecipeLocation: Information Only
Index: About Inform's regular expression support
Description: Some footnotes on Inform's regular expressions, and how they compare to those of other programming languages.
For: Untestable

^^{regular expressions}

There is not really any unanimity about what regular expression language is. The unix tools sed and grep extend on Kleene's original grammar. Henry Spencer's regex library extended on this again, and was a foundation for Perl, but Perl once again went further. Philip Hazel's PCRE, despite the name Perl Compatible Regular Expressions, makes further extensions still, and so on.

Inform's regular expressions are modelled on those of Perl, as the best de facto standard we have, but a few omissions have been inevitable. Inform's regex matcher must occupy source code less than one hundredth the size of PCRE, and it has very little memory. Inform aims to behave exactly like Perl except as follows:

1. Inform allows angle brackets as synonymous with square brackets, for reasons explained above. This means literal angle brackets have to be escaped as `\<` and `\>` in Inform regular expressions, which is unnecessary in Perl.

2. Inform only has single-line mode, not multiline mode: this removes need for the mode-switches `(?m)` and `(?s)` and the positional markers `\A` and `\Z`. Multiline mode is idiosyncratic to Perl and is a messy compromise to do with holding long files of text as single strings, yet treating them as lists of lines at the same time: this would not be sensible for Inform. Similarly, because there is no ambiguity about how line breaks are represented in Inform strings (by a single `\n`), initial newline convention markers such as `(*ANYCRLF)` are unsupported.

3. The codes `\a`, `\r`, `\f`, `\e`, `\0` for alarm, carriage return, form feed, escape and the zero character are unsupported: none of these can occur in an Inform string.

4. Inform does not allow characters to be referred to by character code (whereas Perl allows `\036` for an octal character code, `\x7e` for a hexadecimal one, `\cD` for a control character). This is because we do not want the user to know whether text is internally stored as ZSCII or Unicode.

5. Inform's character class `\p` (and its negation `\P`) have no equivalent in Perl, and Inform's understanding of `\w` is different. Perl defines this as an upper or lower case English letter, underscore or digit, which is good for programming-language identifiers, but bad for natural language - for instance, `é` is not matched by `\w` in Perl, but unquestionably it appears in words. Inform therefore defines `\w` as the negation of `\s` union `\p`.

6. Inform supports only single-digit grouping numbers `\1` to `\9`, whereas Perl allows `\10`, `\11`, ...

7. POSIX named character ranges are not supported. These are only abbreviations in any case, and are not very useful. (Note that the POSIX range `[:punct:]`, which is supposedly for punctuation, includes many things we do not want to think of that way - percentage signs, for instance - and so `\p` has a more natural-language-based definition.)

8. Character classes can be used inside ranges, so that `<\da-f>` is legal, but not as ends of contiguous runs, so that `<\d-X>` is not legal. (As reckless as this is, it is legal in Perl.)

9. For obvious reasons, escapes to Perl code using the notation `(?{...})` are unsupported, and so is the Perl iteration operator `\G`.

10. Perl's extended mode `(?x)`, a lexical arrangement which allows expressions to be expanded out as little computer programs with comments, is unsupported. It would look awful syntax-coloured in the Inform interface and is not a style of coding to be encouraged.

Inform further does not support the Python extension of named subexpression groups, nor the Java extension of the possessive quantifier `++`. There was only so much functionality we could squeeze in.

As verification of Inform's matching algorithm, we took the Perl 5 source code's notorious `re-test.txt` set of 961 test cases, removed the 316 using features unsupported by Inform (220 tested multiline mode, for instance), and ran the remaining 645 cases through Inform. It agrees with Perl on 643 of these: the two outstanding are –

1. Perl is able to match `^(a\1?){4}$` against `aaaaaa` but Inform is not - Inform's backtracking is not as good when it comes to repetitions of groupings which are recursively defined. (Note that the optional `\1` match refers to the value of the bracketed expression which contains it, so that the interpretation is different on each repetition. Here to match we have to interpret `?` as 0, 0, 1, 0 repeats respectively as we work through the `{4}`.)

2. Perl matches `((<a-c>)b*?\2)*` against `ababbbcbc` finding the match `ababb`, whereas Inform finds the match `ababbbcbc`. This is really a difference of opinion about whether the outer asterisk, which is greedy, should be allowed three matches rather than two if to do so requires the inner asterisk, which is not greedy, to eat more than it needs on one of those three matches.

Case 1 is a sacrifice to enable Inform's back-tracking to use less memory. Case 2 simply seems unimportant.


Example: * About the examples
Location: Preface
RecipeLocation: Preface
Index: About the examples
Description: An explanation of the examples in this documentation, and the asterisks attached to them. Click the heading of the example, or the example number, to reveal the text.
For: Untestable

^^{examples}

This is the first of about 400 numbered examples. In a few cases, such as this one, they provide a little background information, but almost all demonstrate Inform source text. The techniques demonstrated tend to be included either because they are frequently asked for, or because they show how to achieve some interesting effect.

The same examples are included in **both** of the books of documentation, but in a different order: in *Writing with Inform*, they appear near the techniques used to make them work; in *The Inform Recipe Book*, they are grouped by the effects they provide. For instance, an example called [Do Pass Go], about the throwing of a pair of dice, appears in the [Randomness] section of *Writing with Inform* and also in the [Dice and Playing Cards] section of *The Inform Recipe Book*. Clicking the italicised WI and RB buttons at the right-hand side of an example's heading switches between its position in each book.

Many computing books quote excerpts from programs, but readers have grown wary of them: they are tiresome to type in, and may only be fragments, or may not ever have been tested. The authors of Inform have tried to avoid this. All but two dozen examples contain entire source texts. A single click on the paste icon (always placed just left of the double-quoted title) will write the complete source text into the Source panel. All that is then required is to click the Go button, and the example should translate into a working game.

In most cases, typing the single command ``TEST ME`` will play through a few moves to show off the effect being demonstrated. (You may find it convenient to create a "scratch" project file for temporary trials like this, clearing all its text and starting again with each new test.)

As part of the testing process which verifies a new build of Inform, each example in turn is extracted from this documentation, translated, played through, and the resulting transcript mechanically checked. So the examples may even work as claimed. But the flesh is weak, and there are bound to be glitches. We would welcome reports, so that future editions can be corrected.

Each example is loosely graded by difficulty: if they were exercises in a textbook, the asterisks would indicate how many marks each question scores. As a general rule:

Rating   | Difficulty
-------- | ----------
\*       | A simple example, fairly easily guessed.
\*\*     | A complicated or surprising example.
\*\*\*   | An example needing detailed knowledge of many aspects of the system.
\*\*\*\* | A complete scenario, containing material not necessarily relevant to the topic being demonstrated.

In general, the main text of *Writing with Inform* tries never to assume knowledge of material which has not yet appeared, but the trickier examples almost always need to break this rule.

Example: * Access All Areas
Location: Changing the behaviour of rules
RecipeLocation: Magic (Breaking the Laws of Physics)
Index: The Pointy Hat of Liminal Transgression
Description: The Pointy Hat of Liminal Transgression allows its wearer to walk clean through closed doors.
For: Z-Machine

^^{rules: removing} ^^{conditions: for rules} ^^{going+action+: allowing blocked movement}

If somebody tries to walk through a closed door, the `can't go through closed doors rule` usually stops them. This is a rule belonging to the `check going` rulebook. These names are fairly explanatory when written out, but hard to remember: fortunately we don't need to remember them, as the Index panel contains a full inventory of the check, carry out and report rules for every action, showing all of their names and the order in which they are checked. (We can also find out which rules are stopping an action by typing the testing command ``ACTIONS``.)

Here we make the rule do nothing provided a condition holds:

	{*}"Access All Areas"
	
	The extremely difficult door is north of the Standing Room and south of the Room of Walking Upside Down.  It is a locked door.
	
	The player is carrying the Pointy Hat of Liminal Transgression. The hat is wearable.
	
	The can't go through closed doors rule does nothing when the Hat is worn.
	
	Test me with "n / wear hat / n".

(The Pointy Hat may be useful in debugging a game, even if it never makes it into the final published work.)


Example: ** Actaeon
Location: Scope
RecipeLocation: Travelling Characters
Index: FOLLOW command
Description: A ``FOLLOW`` command allowing the player to pursue a person who has just left the room.
For: Z-Machine

^^{>FOLLOW}

Suppose we want the player to be able to go after characters who are moving around the map. The trick, of course, is that once characters are gone they are no longer visible to `"follow [person]"`, so we need `"follow [any person]"` to find them.

	{*}"Actaeon"
	
	A person has a room called last location.
	
	Understand "follow [any person]" as following. Understand the commands "chase" and "pursue" as "follow".
	
	Following is an action applying to one visible thing.
	
	Check following:
		if the noun is the player, say "Wherever you go, there you are." instead;
		if the noun is visible, say "[The noun] is right here." instead;
		if the last location of the noun is not the location, say "It's not clear where [the noun] has gone." instead.

Here again the best route comes in handy:

	{**}Carry out following:
		let the destination be the location of the noun;
		if the destination is not a room, say "[The noun] isn't anywhere you can follow." instead;
		let aim be the best route from the location to the destination;
		say "(heading [aim])[line break]";
		try going aim.
	
	Corinth is a room. Athens is east of Corinth. Epidaurus is southeast of Corinth and east of Mycenae. Mycenae is south of Corinth. Olympia is west of Mycenae. Argos is south of Mycenae. Thebes is northwest of Athens. Pylos is south of Olympia. Sparta is east of Pylos and south of Argos. Delphi is northwest of Thebes.
	
	Artemis is a woman in Corinth.

We do also have to make sure that whenever we move a person from room to room, we record where they were moved from; otherwise, our clever restrictions about whom the player can pursue will not work properly.

	{**}To move (pawn - a person) tidily to (target - a room):
		now the last location of the pawn is the holder of the pawn;
		move the pawn to the target.
	
	Every turn:
		let current location be the location of Artemis;
		let next location be a random room which is adjacent to the current location;
		if Artemis is visible, say "Artemis heads to [the next location].";
		move Artemis tidily to next location;
		if Artemis is visible, say "Artemis arrives from [the current location]."
	
	Test me with "wait / follow artemis / follow artemis / follow artemis".


Example: ** Actor's Studio
Location: Stored actions
RecipeLocation: Cameras and Recording Devices
Index: Video camera that records all actions
Description: A video camera that records actions performed in its presence, and plays them back with time-stamps.
For: Z-Machine

^^{actions: stored actions} ^^{stored actions} ^^{actions: as values} ^^{values: actions as values}

Here we construct a video camera to track and play back actions:

	{*}"The Actor's Studio"
	
	Section 1 - The Video Camera
	
	The video camera is a thing carried by the player.
	
	Table of Videotape
	recorded action	time stamp
	waiting	9:00 AM
	with 25 blank rows.
	
	Mode is a kind of value. The modes are idle, recording, and playing back. The video camera has a mode. The video camera is idle.
	
	Understand "play back" as playing back. Instead of switching on the camera, try tuning the camera to recording. Instead of switching off the camera, try tuning the camera to idle.
	
	The description of the video camera is "It is currently [mode]; its available settings are idle, recording, and playing back."
	
	Understand "set [camera] to [a mode]" as tuning it to. Tuning it to is an action applying to one thing and one mode.
	
	Instead of setting the camera to something:
		say "The available settings are idle, recording, and playing back."
	
	Check tuning it to:
		if the noun is not the camera, say "Only the video camera can be set to [the mode understood]." instead.
	
	Carry out tuning it to:
		now the mode of the noun is the mode understood.
	
	Report tuning it to:
		say "You set [the noun] to [mode understood]."
	
	After an actor doing something when the video camera is recording:
		if the current action is tuning the video camera to recording, make no decision;
		if the number of blank rows in the Table of Videotape is greater than zero:
			choose a blank row in the Table of Videotape;
			now the recorded action entry is the current action;
			now the time stamp entry is the time of day;
		otherwise:
			now the video camera is idle;
			say "The video camera runs out of recording memory and switches off.";
		continue the action.
	
	Every turn when the video camera is playing back:
		say "On the camera screen, you see [run paragraph on]";
		let starting playback be false;
		repeat through the Table of Videotape:
			if the recorded action entry is not waiting:
				now starting playback is true;
				say "[line break] -- [if the actor part of the recorded action entry is the player]you [end if][the recorded action entry], time stamped at [time stamp entry]";
				blank out the whole row;
		if starting playback is false, say "only static.";
		otherwise say paragraph break.
	
	Section 2 - The Scenario
	
	The Actor's Studio is a room. Lucas is a man in the Actor's Studio. Persuasion rule: persuasion succeeds.
	
	The Studio contains an edible thing called a croissant.
	
	Test me with "set camera to recording / x lucas / lucas, take inventory / lucas, eat croissant / set camera to playing back / z".

Notice that both Lucas's implied taking action (picking up the croissant) and his eating action are recorded on the same move.


Example: *** Aftershock
Location: New activities
RecipeLocation: Televisions and Radios
Index: Radios and other devices active when switched on
Description: Modifying the rules for examining a device so that all devices have some specific behaviour when switched on, which is described at various times.
For: Z-Machine

^^{activities: defining} ^^{defining: activities} ^^{switched on / off (device)+prop+}

The built-in behaviour of Inform is to print a line after a device is examined, saying whether the item is on or off. This is often inappropriate, and we could simply turn off that behaviour in general by instructing Inform to ignore the `examine devices rule` (see the chapter on [Rulebooks]).

Perhaps, though, we would like continue to have a short passage about the action of any switched on device; we'd just like a little more control over what it says from time to time. And in that case, we might change the rule to give a new activity control over that portion of the description:

	{*}"Aftershock"
	
	Section 1 - Showing actions
	
	Showing action of something is an activity.
	
	Rule for showing action of something (called item):
		if the item is switched on, say "[The item] is switched on.";
		otherwise say "[The item] is switched off."

Borrowing from the rulebooks chapter, we can replace the standard `examine devices rule` with something that uses this activity.

	{**}The new described devices rule is listed instead of the examine devices rule in the carry out examining rules.
	
	This is the new described devices rule:
		if the noun is a device:
			carry out the showing action activity with the noun;
			now examine text printed is true.

Thus far we have essentially replicated the original behaviour, but we've made it possible to write specialised behaviour for devices, and to invoke that behaviour in other places:

	{**}Report switching on something:
		say "You flip a switch. ";
		carry out the showing action activity with the noun instead.

This might be useful for an electric lamp kind:

	{**}Section 2 - Electric Lamps
	
	An electric lamp is a kind of device.
	
	Rule for showing action of an electric lamp (called item):
		if the item is switched on, say "[The item] is lit[if the number of visible lit things is greater than 1], competing with [the list of visible lit things which are not the item][end if].";
		otherwise say "[The item] is dark."
	
	Carry out switching on an electric lamp: now the noun is lit. Carry out switching off an electric lamp: now the noun is unlit.
	
	{**}Section 2 - The Scenario
	
	The time of day is 3:47 AM. When play begins, now the right hand status line is "[time of day]".
	
	The Downstairs Hallway is a dark room. "The only room in the house with no furniture and almost nothing on the walls. At times like this you always notice the crack in the plaster, originating near the light fixture and running almost all the way to the wall."
	
	A plastic jug of filtered water is in the Downstairs Hallway. The description is "Five gallons, not that that will last you very long, hot as it has been lately."
	
	The crack is scenery in the Hallway. The description is "No, the ceiling isn't going to fall on you today."
	
	The light fixture is an electric lamp in the Hallway. It is switched on, lit, and scenery. The description is "A plain globe of frosted glass containing the light bulb. Nothing special, and you never think about it except when, as now, you are forced to spend hours in this room."
	
	The flashlight is an electric lamp carried by the player. The description is "A shiny red flashlight." The portable radio is a device carried by the player. The description is "A small battery-operated radio which you received for free with your subscription to US News & World Report. It has served you well through many earthquakes past."

And with our activity, we can override the flashlight's electric lamp behaviour with new behaviour:

	{**}Rule for showing action of the flashlight:
		if the flashlight is switched on, say "A strong, narrow beam of light shines from the flashlight.";
		otherwise say "It is currently switched off."

...or give special actions for the radio:

	{**}Rule for showing action of the radio:
		if the radio is switched on, say "Through the static, you pick up pieces of discussion: a 6.7 on the Richter scale, epicenter... something about Topanga... but it crackles out again.";
		otherwise say "The radio is silent. You're saving the batteries."
	
	Instead of listening in the presence of the switched on radio:
		carry out the showing action activity with the radio instead.
	
	Test me with "examine light / switch light off / switch flashlight on / switch radio on / examine radio / examine flashlight".


Example: * Age of Steam
Location: Using the Scene index
RecipeLocation: Scene Changes
Index: Scene which starts and finishes
Description: The railway-station examples so far put together into a short game called "Age of Steam".
For: Z-Machine

^^{scenes: conditions for scenes} ^^{scenes: rules run at beginning} ^^{scenes: rules run at end}

The following source is very short and simple, yet it already feels surprisingly interesting in play, because something is going on which the player does not control but must observe. The single scene both starts and finishes.

	{*}"Age of Steam"
	
	The Station is a room. "Eynforme Halt is a raised platform fringed with cowslip: a whistle-stop with no more than a signal and a water-tank."
	
	The Flying Scotsman is fixed in place. "The Flying Scotsman, fastest train in the world, is now at a dead standstill."
	
	Train Stop is a scene. Train Stop begins when the player is in the Station for the third turn. Train Stop ends when the time since Train Stop began is 3 minutes.
	
	When Train Stop begins:
		now the Flying Scotsman is in the Station;
		say "The Flying Scotsman pulls up at the platform, to a billow of steam and hammering."
	
	When Train Stop ends:
		now the Flying Scotsman is nowhere;
		say "The Flying Scotsman inches away, with a squeal of released brakes, gathering speed invincibly until it disappears around the hill. All is abruptly still once more."
	
	Instead of entering the Flying Scotsman, say "Alas, the [time when Train Stop began] arrival is only to take on water, not to set down or pick up."
	
	Test me with "z / z / z / enter flying scotsman / z / z".


Example: * Ahem
Location: Pattern matching
RecipeLocation: Varying What Is Written
Index: Phrase to repeat a rule
Description: Writing a phrase, with several variant forms, whose function is to follow a rule several times.
For: Z-Machine

^^{|/: separating synonymous words in phrase definitions}^^^{punctuation: slash <-- slash} ^^{rules: invoking a rule}

As we see in the example here, it is possible to use slashed variations in more than one place in a phrase, and to offer a number of separate forms. The main rule of thumb to remember is that value inputs for the phrase should always be separated by some text; so

	To do/follow (chosen rule - a rule) exactly/precisely/just/-- (N - a number) time/times:
		....

would cause a problem when we tried to call it with

	follow the throat-clearing rule 2 times.

In general, we probably don't need to make our phrase definitions quite so flexible as this, but it's a good idea to account for "a" vs. "the", and for the possibility of using singular and plural forms, especially when writing extensions or other source to be shared.

	{*}"Ahem"
	
	To do/follow (chosen rule - a rule) exactly/precisely/just (N - a number) time/times:
		repeat with index running from 1 to N:
			follow chosen rule.
	
	This is the throat-clearing rule:
		say "'Ahem,' says [a random visible person who is not the player]."
	
	After waiting:
		do the throat-clearing rule just one time.
	
	Instead of listening:
		follow the throat-clearing rule precisely three times.
	
	Instead of smelling:
		follow the throat-clearing rule exactly 2 times.
	
	Chateau Marmont is a room. Tom, Jack, Zsa-Zsa, and Wilma-Faye are people in the Chateau. Zsa-Zsa and Wilma-Faye are women.
	
	Test me with "wait / smell / listen".


Example: **** Air Conditioning is Standard
Location: Writing a paragraph about
RecipeLocation: Event Scheduling
Index: Paragraphs of flexible descriptions
Description: Uses `writing a paragraph about` to make person and object descriptions that vary considerably depending on what else is going on in the room, including some randomised NPC interactions with objects or with each other.
For: Z-Machine

^^{writing a paragraph about+descactivity+} ^^{paragraph: writing a paragraph about+activity+} ^^{mentioned / unmentioned (thing)+prop+}

	{*}"Air Conditioning is Standard"
	
	Section 1 - The Garage
	
	A person has some text called current occupation. The current occupation of a person is usually "None".
	
	Mood is a kind of value. The moods are bemused, bored, attentive, rapt, and blushing. A person has a mood. A person is usually attentive.
	
	Instead of examining a person:
		now every thing is unmentioned;
		carry out the writing a paragraph about activity with the noun.
	
	Rule for writing a paragraph about a person (called X):
		let the subsequent mention be "Name";
		if the current occupation of X is not "None":
			say "[current occupation of X]. ";
			let the subsequent mention be "He";
			if X is female, let the subsequent mention be "She";
		if X wears something unmentioned:
			if the subsequent mention is "Name", say "[The X] ";
			otherwise say "[subsequent mention] ";
			say "is wearing [a list of unmentioned things worn by X]";
			if X carries something unmentioned, say " and carrying [a list of unmentioned things carried by X]";
			say ".";
		otherwise:
			if X carries something unmentioned:
				if the subsequent mention is "Name", say "[The X] ";
				otherwise say "[subsequent mention] ";
				say " is carrying [a list of unmentioned things carried by X]."
	
	The Garage is a room. "Above the street door is a spectacular art nouveau fanlight, wherein a stained-glass Spirit of Progress bestows the gift of Transportation on mankind.
	
	The sun, gleaming through the hair of Progress, throws amber curls on the macadam floor."
	
	The fanlight is scenery in the Garage. The description is "A semi-circle of stained glass as wide as the garage door, designed by Louis Comfort Tiffany himself. No expense has been spared."
	
	The gift of Transportation is part of the fanlight. The description is "The gift of Transportation is envisioned as a cornucopia disgorging a steam locomotive. And that blue bit of glass might be the Montgolfier balloon."
	
	The Spirit of Progress is part of the fanlight. The description is "It is part of her character to have bare shoulders like that."
	
	The machinist is a bored man. He is in the Garage. He is wearing a grimy pair of overalls. He carries a wrench and a screwdriver. The current occupation of the machinist is "[The machinist] is making some adjustments to [the random thing which is part of the Victorian Car] with his [random thing carried by the machinist]"
	
	The Victorian Car is a device in the Garage. A cast-iron steering wheel, a leather bucket seat, a horn, and a combustion engine are part of the Victorian Car. The seat is an enterable supporter.
	
	Rule for writing a paragraph about a device (called X):
		let the subsequent mention be "Name";
		if the X is unmentioned:
			say "[The X] is here. ";
			let the subsequent mention be "It";
		if something is part of X:
			if the subsequent mention is "Name", say "[The X] ";
			otherwise say "[subsequent mention] ";
			say "[if a mentioned thing is part of X]also [end if]features[if a mentioned thing is part of X], in addition to [the list of mentioned things which are part of X],[end if] [a list of unmentioned things which are part of X]";
			say ".".
	
	Rule for printing the name of the steering wheel while writing a paragraph about a person:
		say "steering wheel".
	
	A supporter has some text called position. The position of a supporter is usually "None".
	
	The Office is west of the Garage. The Office contains a desk. The desk has the position "A [desk] with several dozen drawers stands in the center of the room". On the desk are some papers.
	
	After printing the name of a supporter (called X) which supports an unmentioned thing:
		now X is unmentioned.
	
	Rule for writing a paragraph about a supporter (called X):
		let the subsequent mention be "Name";
		if the position of X is not "None":
			say "[position of X]. ";
			let the subsequent mention be "It";
		if a mentioned thing is on X:
			say "Besides [the list of mentioned things which are on X], ";
			let the subsequent mention be "it";
		if the subsequent mention is "Name", say "[The X] ";
		otherwise say "[subsequent mention] ";
		say "holds [a list of unmentioned things which are on X]."
	
	Section 2 - Schedule
	
	The time of day is 4:38 PM.
	
	At 4:42 PM:
		move the machinist to the Office;
		say "The machinist wanders into the Office to get some paperwork.";
		now every thing carried by the machinist is on the desk;
		now the current occupation of the machinist is "[The machinist] rifles through [the papers] on [the desk]".
	
	At 4:43 PM:
		move the young lady to the Garage;
		if the young lady can be seen by the player,
			say "An attractive young lady walks in from the street, and glances around as though she has never been here before."
	
	At 4:45 PM:
		if the young lady can be seen by the player,
			say "With a not-quite-convincing air of innocence, [the young lady] happens to lean upon [the horn], which bleats loudly.";
		otherwise say "There is a honk from the Garage[if the machinist can be seen by the player]. The machinist looks up with a frown[end if].";
		now the horn is mentioned.
	
	At 4:46 PM:
		move the machinist to the Garage;
		say "The machinist strolls from the Office into the Garage to find out what is going on.";
		now the current occupation of the machinist is "[The machinist] is chatting with [the young lady]. He seems to be demonstrating the various features of [the car], including [the random thing which is part of the car]";
		now the current occupation of the young lady is "[The young lady] is asking [the machinist] a number of questions about [the car]".
	
	At 4:49 PM:
		if the young lady can be seen by the player, say "[The machinist] gives [the young lady] his arm to climb into [the seat].";
		move the young lady to the seat;
		now the young lady is rapt;
		now the current occupation of the young lady is "[The young lady] is turning [the steering wheel] from side to side";
		now the current occupation of the machinist is "[The machinist] is leaning on the door of [the car], pointing out features to [the young lady]";
		move the besotted expression to the machinist;
		now the machinist is wearing the besotted expression.
	
	At 4:52 PM:
		now the sober grey gown is unbuttoned at the neck;
		if the young lady can be seen by the player, say "[The young lady] murmurs something about the wilting heat, and undoes a button or two of her gown. The machinist's expression is comical, or would be, if you weren't annoyed."
	
	Every turn when the player is in the Garage and young lady is on the seat:
		say "You are beginning to feel a little unnecessary in this scene."
	
	Every turn when the player is in the Office and the young lady is on the seat:
		say "There's no sound at all from the other room, not even conversation."
	
	Before going to the Garage when the young lady is on the seat:
		now the sober grey gown is tellingly dishevelled;
		move the young lady to the Garage;
		now the young lady is blushing;
		say "There is a flurry of movement as you enter the room.";
		now the current occupation of the young lady is "[The young lady] stands near the door, tapping her foot nervously";
		now the besotted expression is nowhere;
		now the current occupation of the machinist is "[The machinist] is leaning against [the car], looking smug".
	
	Section 3 - Initially Out of Play
	
	The besotted expression is a wearable thing. The description is "It looks foolish, doesn't it?"
	
	The young lady is a bemused woman. She is wearing a sober grey gown and a pair of black boots. The current occupation of the young lady is "[The young lady] is running a gloved finger along the chassis of [the victorian car]"
	
	Before printing the name of the young lady while writing a paragraph about a person:
		say "[mood of the young lady] "
	
	The description of the grey gown is "Something about the perfect row of tiny buttons has the wrong effect -- at any rate, it is natural to wonder how long they take to undo." The gown can be buttoned almost to the chin, unbuttoned at the neck, or tellingly dishevelled.
	
	Rule for printing the name of the gown when writing a paragraph about a person:
		say "sober grey gown ([sober grey gown condition])"
	
	Test me with "z / look / look / z / look / west / east / z  / look / z / look / z / look / west / east".


Example: *** Alias
Location: Real numbers
RecipeLocation: Telephones
Index: Telephones with standard American-length phone numbers
Description: A telephone with phone numbers of the standard American seven-digit length.
For: Glulx

^^{telephones (implementing)} ^^{kinds: of value} ^^{values: kinds of value}

Seven-digit telephone numbers are too long for Inform to handle when compiling to the Z-Machine, but they will work under Glulx. To have this example succeed, make sure that you have selected the Glulx option in your settings menu.

	{*}"Alias"
	
	A telephone is a kind of thing. Understand "phone" or "telephone" as a telephone.
	
	A phone number is a kind of value. 999-9999 specifies a phone number.

Now we borrow some techniques from the [Understanding] chapter to set up dialing actions:

	{**}Understand "dial [phone number] on [telephone]" as dialing it on. Understand "dial [phone number] on [something]" as dialing it on.
	
	Understand the commands "phone" or "telephone" or "call" as "dial".
	
	Understand "call [text]" or "phone [text]" or "dial [text]" or "telephone [text]" as a mistake ("That's not a number you know.").
	
	Dialing it on is an action applying to one phone number and one thing.
	
	Report dialing it on:
		say "You dial [the phone number understood]."

This much is enough to let us dial telephone numbers and have Inform report that we've done so; it doesn't actually provide a telephone system such that we could reach and converse with other characters (but see the other telephone examples in the recipe book for more on how one might do that).

We'll set up a little political espionage scenario from which our player can make calls:

	{**}The Senator's Junior Suite is a room. "The Senator appears, unfortunately, to have very precise habits: little in the room has been moved from its usual place; the trash can is empty; the bed has been remade[if the blue paper is unexamined]. There may in fact be nothing to find here[end if]."
	
	The bed is an enterable scenery supporter in the Junior Suite.
	
	The player is wearing a housekeeping uniform and a brunette wig. The player carries a telephone called a Nokia.

Borrowing again from the chapter on [Understanding], we might arrange things so that the player knows and can call a few standard numbers with such syntax as ``CALL HOME``:

	{**}Understand "home" as 555-9200.

And what if we'd like to have the player learn some phone numbers during the game?

	{**}A thing can be examined or unexamined. Carry out examining something: now the noun is examined.
	
	Understand "Stephen" as 555-2513 when the blue paper is examined.

This will understand ``CALL STEPHEN`` once the paper is examined; before that, the player will just get the ``That's not a number you know`` response that Inform uses for all attempts to call unknown names.

We'd better plant this paper for the player to find:

	{**}The blue paper is in the drawer. The description of the blue paper is "It reads: 'Call Stephen - 555-2513'."
	
	The drawer is part of the dresser. It is closed and openable. The dresser is in The Senator's Junior Suite. The lamp is on the dresser. The description of the dresser is "The single drawer is [if the drawer is open]open[otherwise]shut[end if]."
	
	Test me with "dial 555-9999 / call home on the telephone / phone the president / call stephen / open drawer / read paper / call stephen / put phone in drawer / close drawer / call stephen".


Example: * Alien Invasion Part 23
Location: Writing and reading tables to external files
RecipeLocation: Start-Up Features
Index: Preferences file loaded on replaying
Description: Keeping a preference file that could be loaded by any game in a series.
For: Glulx

^^{files (data files): reading / writing tables} ^^{tables: reading / writing to data files}

Suppose that we have a series of games each of which allows the player to select a puzzle difficulty level. When the player plays a new game in the series, we want them to start out by default with the same difficulty level they faced earlier on, so we store this information in a small preferences file, as follows:

	{*}"Alien Invasion Part 23"
	
	A difficulty is a kind of value. The difficulties are easy, moderate, hard, and fiendish.
	
	Understand "use [difficulty] puzzles" as selecting difficulty. Selecting difficulty is an action out of world, applying to one difficulty.
	
	Carry out selecting difficulty:
		choose row 1 in the Table of Preference Settings;
		now challenge level entry is difficulty understood;
		say "Puzzles will be [challenge level entry] from now on."
	
	The File of Preferences is called "prefs".
	
	When play begins:
		if File of Preferences exists:
			read File of Preferences into the Table of Preference Settings;
		choose row 1 in the Table of Preference Settings;
		say "(The current puzzle difficulty is set to [challenge level entry].)"
	
	Check quitting the game:
		write File of Preferences from the Table of Preference Settings.
	
	Table of Preference Settings
	challenge level
	easy
	
	The Sewer Junction is a room.

Our preference file is restricted to a single option here for simplicity's sake, but we could keep track of more information – whether the player preferred verbose or brief room descriptions, screen configurations, and so on.

If we were disposed to be somewhat crueler, we could use a similar method to make the player finish each episode of the series in order to unlock the next. All we would need to do is store a numerical password in our preferences file when the player finished a given level; the next level would check, say, the Table of Completed Levels for that password, and refuse to play unless the right number were present.


Example: * All Roads Lead to Mars
Location: Adjacent rooms and routes through the map
RecipeLocation: Map
Index: Rooms player is forced to visit in order
Description: Layout where the player is allowed to wander any direction he likes, and the map will arrange itself in order so that he finds the correct next location.
For: Z-Machine

^^{connections between rooms: changing}

Suppose we want to allow the player to wander freely in any direction, but ourselves maintain control over the order in which they encounter the rooms. This sort of effect emphasises the order of the story-telling over any kind of rigorous simulation of space; on multiple play-throughs, the player might not find all the same rooms in the same locations.

	{*}"All Roads Lead to Mars"
	
	Before going a direction (called way) when a room (called next location) is not visited:
		let further place be the room the way from the location;
		if further place is a room, continue the action;
		change the way exit of the location to the next location;
		let reverse be the opposite of the way;
		change the reverse exit of the next location to the location.
	
	The Open Plain is a room. "A wide-open grassy expanse, from which you could really go any way at all."
	
	The Hilly Place is a room. "The grassland gives way to a somewhat more hilly area, though there is still very little to guide you any particular way."
	
	The Stream is a room. "This is the third place you've been today, and so the stream is welcome. How refreshing!"
	
	Test me with "n / s / e / e".

If we wanted still to be able to find routes between places, we could define a relationship of connection between rooms, which we would add to as we went along.


Example: * Alpaca Farm
Location: New commands for old grammar
RecipeLocation: Clarification and Correction
Index: USE action which divines rational behaviour for a wide range of possible nouns
Description: A generic ``USE`` action which behaves sensibly with a range of different objects.
For: Z-Machine

^^{actions: defining new actions} ^^{defining: actions} ^^{understanding: verbs} ^^{grammar tokens: for kinds of thing} ^^{kinds: in grammar tokens} ^^{descriptions (references to things): in grammar tokens}

This example takes the ordering of grammar lines to its logical extreme, sorting the player's input into different categories depending on the kind and condition of the objects mentioned.

	{*}"Alpaca Farm"
	
	Understand "use [an edible thing]" as eating.
	
	Understand "use [a wearable thing]" as wearing.
	
	Understand "use [a closed openable container]" as opening. Understand "use [an open openable container]" as closing.
	
	Understand "use [something preferably held] on [a locked lockable thing]" as unlocking it with (with nouns reversed). Understand "use [something preferably held] on [an unlocked lockable thing]" as locking it with (with nouns reversed).
	
	Understand "use [a switched off device]" as switching on.
	
	Understand "use [something]" as using. Using is an action applying to one thing. Carry out using: say "You will have to be more specific about your intentions."
	
	Understand "use [a door]" as opening. Understand "use [an open door]" as entering.
	
	The Llama Pen is a room. North of the Pen is the gate. The gate is a door. North of the gate is the Rocky Path. The brown llama is an animal in the Llama Pen.
	
	Appearance is a kind of value. The appearances are muddy, scruffy, fluffy, and dapper. The brown llama has an appearance. The brown llama is muddy. Before printing the name of the brown llama, say "[appearance] ". Before printing the name of the brown llama while grooming: say "now-[if appearance of the brown llama is less than dapper]merely-[end if]".
	
	A grooming tool is a kind of thing. Understand "use [a grooming tool] on [something]" as grooming it with (with nouns reversed). Grooming it with is an action applying to two things. Understand "groom [something] with [something]" as grooming it with.
	
	Carry out grooming it with:
		if the appearance of the noun is less than dapper, now the appearance of the noun is the appearance after the appearance of the noun.
	
	Report grooming it with:
		say "You attend diligently to the appearance and hygiene of [the noun]."
	
	Instead of using a grooming tool in the presence of the brown llama:
		try grooming the brown llama with the noun.
	
	The player carries some nail nippers, a slicker brush, and an apple. The apple is edible. The brush and the nippers are grooming tools. The player wears a sombrero.
	
	The description of the nail nippers is "Ten inches long, to give you the necessary leverage to cut tough llama toenails. It still helps to soften them up by making the llama stand in a bucket of water first, though."
	
	The description of the slicker brush is "Fine, angled soft bristles set into a broad back, perfect for removing mud from the coat of a long-woolled llama."
	
	The industrial-strength blower is a fixed in place device in the Llama Pen. "Attached to the nearest wall, on its own movable boom, is an industrial-strength blower for doing llama hair."
	
	Understand "use [switched off blower]" as switching on. Understand "use [switched on blower] on [brown llama]" as grooming it with (with nouns reversed). Instead of using the blower in the presence of the brown llama, try grooming the brown llama with the blower.
	
	Test me with "use gate / use blower / use nippers / use brush / use apple / remove sombrero / use sombrero".

Whether we actually want a ``USE`` action is a subject of some theoretical debate in the IF community. On the one hand, it helps avoid guess-the-verb problems where the player cannot figure out what term to use in order to express a fairly simple idea. On the other, it encourages the player to think that all items have one and exactly one use, rather than getting them to consider the range of possibilities that arise from having a complex vocabulary.


Example: * Alpha
Location: Regular expression matching
RecipeLocation: Testing
Index: Testing command
Description: Creating a beta-testing command that matches any line starting with punctuation.
For: Z-Machine

^^{regular expressions: in the player's command} ^^{testing commands: comments in transcripts from beta testers} ^^{reading a command+activity+: to find comments from testers}

Sometimes we want to let testers of a game insert their own comments during a transcript, without those comments wasting turns of the game or producing lengthy or inappropriate parser errors. Many testers have a habit of prefacing comments with a punctuation mark, so let's say that we'd like to catch any command that starts with any punctuation at all:

	{*}"Alpha"
	
	When play begins:
		say "Hi, Larry! Thanks for testing my game!!"
	
	Unimplemented Room is a room. "Room description goes here..."
	
	The scary troll is a man in Unimplemented Room.
	
	After reading a command (this is the ignore beta-comments rule):
		if the player's command matches the regular expression "^\p":
			say "(Noted.)";
			reject the player's command.
	
	Test me with "x me / x troll / !this game is a bit dull so far / kiss troll / ? does this troll do anything? / :yawn".


Example: * America Stands Tall
Location: Notations with multiple parts
RecipeLocation: Volume, Height, Weight
Index: Feet and inches
Description: Describing height in feet and inches.
For: Z-Machine

^^{units of measure: with multiple numeric components} ^^{defining: units of measure with parts} ^^{understanding: numbers with units}

	{*}"America Stands Tall"
	
	The Oval Office is a room. Josh and Toby are men in the Oval. A height is a kind of value. 5 foot 11 specifies a height. A person has a height. Josh is 5 foot 8. Toby is 5 foot 10.
	
	Height guessing is an action applying to one thing and one height. Understand "guess [someone] is [height]" as height guessing.
	
	Check height guessing:
		if the noun is not a person, say "You can only guess the height of people." instead.
		
	Carry out height guessing:
		let the guess be the height understood;
		let the true answer be the height of the noun;
		if the guess is the true answer, say "Spot on!";
		if the true answer is greater than the guess, say "No, [the noun] is taller than that.";
		if the true answer is less than the guess, say "No, [the noun] is shorter than that."
	
	Test me with "guess josh is 6 foot 3 / guess josh is 5 foot 9 / guess josh is 5 foot 3 / guess josh is 5 foot 8".

Example: * Anchorite
Location: New commands for old grammar
RecipeLocation: Entering and Exiting, Sitting and Standing
Index: GET DOWN and DOWN understood as EXIT
Description: By default, Inform understands ``GET OFF``, ``GET UP``, or ``GET OUT`` when the player is sitting or standing on an enterable object. We might also want to add ``GET DOWN`` and ``DOWN`` as exit commands, though.
For: Z-Machine

^^{>GET: (GET DOWN) and (DOWN) understood as (EXIT)+commandpart+}

With ``GET DOWN``, we can replace the whole command, which will not interfere with the normal function of the ``TAKE`` verb, or allow the player to attempt to ``GET`` any other directions:

	{*}"Anchorite"
	
	The Solitary Place is a room. "A glittering, shimmering desert without either locusts or honey." The pillar is an enterable supporter in the Solitary Place. "The broken pillar is short enough to climb and sit on." The description of the pillar is "Once it was a monument: a long frieze of battles and lion-hunts spirals up the side, in honor of an earthly king." The player is on the pillar.
	
	Understand "get down" as exiting.

This doesn't cover the case where the player just types ``DOWN``, and we don't want to preempt the normal operation of the ``GO`` action here. So instead of writing a new understand instruction, we might catch this one at the action-processing level:

	{**}Instead of going down when the player is on a supporter:
		try exiting.
	
	Test me with "down / enter pillar / get down / down / get down".


Example: * Annoyotron Jr
Location: How many turns?
RecipeLocation: Liveliness
Index: Child who asks if we're there yet
Description: A child who after a certain period in the car starts asking annoying questions.
For: Z-Machine

^^{characters (people): acting spontaneously: asking questions} ^^{actions: spontaneous by other people}

	{*}"Annoyotron Jr"
	
	The Minivan is a room. The Open Road is outside from the Minivan. Pete is a man in the Minivan. "Pete [if the player has been in the Minivan for 3 turns]is starting to look bored[otherwise]is playing with his travel activity book[end if]."
	
	Every turn:
		if the player has been in the Minivan for 5 turns, say "'Are we there [if saying no]now?'[otherwise]yet?' asks Pete.[end if]"
	
	Instead of saying no:
		say "'Oh,' says Pete. There is a blessed, momentary silence."
	
	Instead of going to the Open Road:
		say "You leap to your death.";
		end the story.
	
	Test me with "z / z / look / g / g / g / no / z / z / z / no / z / out".


Example: * Ant-Sensitive Sunglasses
Location: What are activities?
RecipeLocation: Room Descriptions
Index: Varying room description text
Description: What are activities good for? Controlling output when we want the same action to be able to produce very flexible text depending on the state of the world -- in this case, making highly variable room description and object description text.
For: Z-Machine

^^{rooms+kind+: descriptions: changing based on activity} ^^{descriptions (displayed): varying based on activity}

Suppose we want to create an object – or maybe even a series of objects – that warp the player's perception of every room description and object around them.

We've already seen some ways to create variations in text. For instance, we could make a room description with if substitutions in it, like so:

	The Kitchen is a room. "[if the player is wearing the sunglasses]Are ants coming out of the sink? No, probably no.[otherwise]A small kitchen tucked into a corner of the vacation house. There is storage space for five or six cups, a sink, a two-ring stove; nothing else to speak of.[end if]"

That works fine if we have one or two variations we want to add; it's not so good if we're going to have several items that work like the sunglasses, or if we want the sunglasses to override the description of every room in the house.

A slightly more flexible method is to use a substitution that calls out to a say phrase, like this:

	The Kitchen is a room. "[kitchen-description]"
	
	To say kitchen-description:
		if the player is wearing the sunglasses:
			say "Are ants coming out of the sink? No, probably no.";
		otherwise:
			say "A small kitchen tucked into a corner of the vacation house. There is storage space for five or six cups, a sink, a two-ring stove; nothing else to speak of."

But again this doesn't handle the case of overriding multiple rooms at once very well.

When we reach a point where we need a given piece of text to be very flexible depending on the world model, it's time to use an activity.

Activities offer several advantages. One, we can create an activity like this:

	Printing the room-description of something is an activity.

and then write a rule that applies to multiple rooms at once, like:

	Rule for printing the room-description of a room when the player wears the sunglasses:
		say "The walls look like they're covered with ants. Just a coincidence, I'm sure."

Inform's usual rule-ranking also means that more-specific rules will override less-specific ones, so we could add

		Rule for printing the room-description of the Kitchen when the player wears the sunglasses:
		say "Are ants coming out of the sink? No, probably not."

and have that rule override the behaviour of the activity just in the kitchen. Meanwhile, our base room descriptions remain straightforward and uncluttered by if-statements.

Several other examples will show how to hook activities into existing actions: [Crusoe] goes into detail about how how to make the descriptions of things more variable, and [Aftershock] demonstrates activities for describing the behaviour of switchable devices.

Here, we preview all of those methods, just to get a sense of how they work and why they might be useful in controlling a game. Subsequent chapters go into more detail about the syntax of creating activities and the list of activities that are already defined by Inform.

	{*}"Ant-Sensitive Sunglasses"
	
	Part 1 - Procedure

To add a new activity to an existing Inform rule, we need to do three things:

1) Define our new activity.

2) Give a basic rule that says what is supposed to happen when that activity occurs, as in `Rule for...`

3) Replace the existing rule in Inform's rulebooks with a new one that calls on our activity.

Here we do this with examining:

	{**}Section 1 - Item Description
	
	Printing the description of something is an activity.

Now, by default, we want to print the description property; we just want the option to write some extra rules overriding that property. So we tell Inform that our most basic rule for printing the description of something is just to give that description text:

	{**}Rule for printing the description of something (called item):
		if the description of the item is not "":
			say "[description of item][paragraph break]";
		otherwise:
			say "You see nothing special about [the item].".

Next, we need the standard examining rule to look at our printing-the-description activity:

	{**}The activity-based examining rule is listed instead of the standard examining rule in the carry out examining rules.
	
	This is the activity-based examining rule:
		carry out the printing the description activity with the noun;
		rule succeeds.

Now we do the same thing to room descriptions.

	{**}Section 2 - Room Description
	
	Printing the room-description of something is an activity.
	
	Rule for printing the room-description of a room (called item):
		if the description of the item is not "":
			say "[description of item][paragraph break]";
		otherwise:
			do nothing instead.
	
	The activity-based room description body text rule is listed instead of the room description body text rule in the carry out looking rules.

Our replacement rule this time around is a little bit trickier just because the rule that we're replacing is a complicated one: describing a room already checks to see whether there's light to see by, whether the player has turned off room descriptions when entering a room for the second time, and whether the player character is (say) inside a closed box they can't see out of.

But all of those details are re-copied from the Standard Rules, and the important thing is that, at the end, we again carry out our activity.

	{**}This is the activity-based room description body text rule:
		if the visibility level count is 0:
			if set to abbreviated room descriptions, continue the action;
			if set to sometimes abbreviated room descriptions and
				abbreviated form allowed is true and
				darkness witnessed is true,
				continue the action;
			begin the printing the description of a dark room activity;
			if handling the printing the description of a dark room activity,
				say "It is pitch dark, and you can't see a thing.";
			end the printing the description of a dark room activity;
		otherwise if the visibility ceiling is the location:
			if set to abbreviated room descriptions, continue the action;
			if set to sometimes abbreviated room descriptions and abbreviated form
				allowed is true and the location is visited, continue the action;
			carry out the printing the room-description activity with the location.
	
	Section 3 - Device Description
	
	Showing action of something is an activity.
	
	Rule for showing action of something (called item):
		if the item is switched on, say "[The item] is switched on.";
		otherwise say "[The item] is switched off."
	
	The activity-based described devices rule is listed instead of the examine devices rule in the carry out examining rules.
	
	This is the activity-based described devices rule:
		if the noun is a device:
			carry out the showing action activity with the noun;
			now examine text printed is true.
	
	Report switching on something:
		say "You flip a switch. ";
		carry out the showing action activity with the noun instead.
	
	Part 2 - Scenario
	
	The Kitchen is a room. "A small kitchen tucked into a corner of the vacation house. There is storage space for five or six cups, a sink, a two-ring stove; nothing else to speak of."
	
	The microwave is a device in the Kitchen.
	
	South of the Kitchen is the Living Area. The description of the Living area is "A whitewashed living/dining/reclining area in what used to be a shepherd's stone hut, but now costs vacationers 600 euros a week. It offers no mod cons, only a straight view of the Mediterranean and a wobbly writing table."
	
	Rule for printing the room-description of a room when the player wears the sunglasses:
		say "The walls look like they're covered with ants. Just a coincidence, I'm sure[antsy]."
	
	Rule for printing the room-description of the Kitchen when the player wears the sunglasses:
		say "Are ants coming out of the sink? No, probably not[antsy]."
	
	Rule for printing the description of something (called the item) when the player wears the sunglasses:
		say "[The item] [are] [one of]ant-colored[or]ant-legged[or]covered in ants[at random][antsy]."
	
	Rule for showing action of the microwave:
		say "The microwave hums meaningfully to itself."
	
	Rule for showing action of the microwave when the player wears the sunglasses:
		say "The microwave hums as though inhabited by a billion ants[antsy]."
	
	The player carries sunglasses of freakiness and an apple. The apple is edible. The sunglasses are wearable.
	
	ant-paranoia is a number that varies.
	
	To say antsy:
		increase ant-paranoia by 1;
	
	Every turn:
		if the ant-paranoia is greater than 3:
			say "Augh! AUUUGH! GET THEM OFF--";
			end the story saying "You have lost your mind."
	
	Test me with "look / turn on microwave / turn off microwave / x apple / x sunglasses / s / wear sunglasses / look / x apple / n / turn on microwave".


Example: ** Anteaters
Location: Stored actions
RecipeLocation: Remembering, Converting and Combining Actions
Index: Device to remember and play back actions
Description: The player carries a gizmo that is able to record actions performed by the player, then force them to repeat those actions when the gizmo is dropped. This includes storing actions that apply to topics, as in ``LOOK UP ANTEATER COLONIES IN THE GUIDE``.
For: Z-Machine

^^{actions: stored actions} ^^{stored actions} ^^{actions: as values} ^^{values: actions as values}

	{*}"Anteaters"
	
	A book is a kind of thing. Understand "book" as a book. A book has a table name called the contents.
	
	Report consulting a book about:
		say "You flip through [the noun], but find no reference to [the topic understood]." instead.
	
	Instead of consulting a book about a topic listed in the contents of the noun:
		say "[reply entry][paragraph break]".
	
	The Guide to Desert Fauna is a book. The contents of the Guide is the Table of Critters.
	
	Table of Critters
	topic		reply
	"spines"		"You flip through the Guide for a while and eventually realise that spines are flora, not fauna."
	"anteater colonies"	"The giant anteater, which grows to six feet in size and can kill a jaguar, is a solitary animal, found in many habitats, including grasslands, deciduous forests and rainforests. It does not form colonies. That's ants. They're actually quite easy to tell apart."
	
	Death Valley is a room. The Guide is in the Valley.
	
	The gizmo is in Death Valley. The gizmo has an action called idea. The description of the gizmo is "The gizmo is hard to describe, but it projects an idea of [idea]."
	
	Before when the player carries the gizmo and the idea of the gizmo is waiting:
		say "[The gizmo] eagerly soaks up the whole idea of [the current action].";
		now the idea of the gizmo is the current action.
	
	After dropping the gizmo:
		say "The percussion of the fall seems to have shaken the gizmo's idea loose! There's nothing for it now but [idea of the gizmo].";
		try the idea of the gizmo;
		now the idea of the gizmo is waiting.
	
	Test me with "get guide / look up spines in guide / x gizmo / get gizmo / i / x gizmo / drop gizmo / get gizmo / look up anteater colonies in guide / x gizmo / drop gizmo".


Example: * Apples
Location: Asking which do you mean
RecipeLocation: Clarification and Correction
Index: Disambiguation question giving items more explicit names
Description: Prompting the player on how to disambiguate otherwise similar objects.
For: Z-Machine

^^{which: asking which do you mean+activity+} ^^{disambiguation: of player commands: printing disambiguation request} ^^{names: when (asking which do you mean)+sourcepart+}

Inform by default detects whether two objects can be disambiguated by any vocabulary available to the player. If so, it asks a question; if not, it picks one of the identical objects at random.

Generally this produces good behaviour. Occasionally, though, two objects have some distinguishing characteristic that doesn't appear in the object name. For instance, suppose we've created a class of apples that can be told apart depending on whether they've been bitten or not:

	An apple is a kind of thing. Consumption is a kind of value. The consumptions are pristine and bitten. An apple has a consumption. The description of an apple is "It is [consumption]."
	
	Understand the consumption property as describing an apple.

The player can meaningfully type ``EAT BITTEN APPLE`` or ``EAT PRISTINE APPLE`` but if they type ``EAT APPLE`` Inform will, annoyingly, ask

	Which do you mean, an apple or the apple?

This gives the player no indication of why Inform is making a distinction. So here we add a special `printing the name rule` to get around that situation:

	{*}"Apples"
	
	Orchard is a room.
	
	An apple is a kind of thing. Consumption is a kind of value. The consumptions are pristine and bitten. An apple has a consumption. The description of an apple is "It is [consumption]."
	
	Understand the consumption property as describing an apple.
	
	Before printing the name of an apple while asking which do you mean: say "[consumption] ". Before printing the plural name of an apple while asking which do you mean: say "[consumption] ".
	
	The player carries three apples.
	
	Instead of eating a pristine apple (called the fruit):
		say "You take a satisfying bite.";
		now the fruit is bitten.
	
	Instead of eating a bitten apple (called the fruit):
		say "You consume the apple entirely.";
		now the fruit is nowhere.

Inform will also separate the bitten from the pristine apples in inventory listings and room descriptions, even though it's not clear why; we can improve on that behaviour thus:

	{**}Before listing contents: group apples together.
	
	Rule for grouping together an apple (called target):
		let source be the holder of the target;
		say "[number of apples held by the source in words] apple[s], some bitten".
	
	Before printing the plural name of an apple (called target):
		let source be the holder of the target;
		if every apple held by the source is bitten, say "bitten ";
		if every apple held by the source is pristine, say "pristine ".
	
	Test me with "i / eat apple / i / eat apple / pristine / i / eat apple / pristine / i".


Example: *** As The Crow Flies To Iffley Lock
Location: Parts corresponding to kinds
RecipeLocation: Continuous Spaces and The Outdoors
Index: Grid references
Description: Calculated walking distances based on grid references at start and end of a walk.
For: Glulx

^^{units of measure: defining: with parts of a kind of value} ^^{defining: units of measure with parts: with parts of a kind of value} ^^{|corresponding to: in defining units of measure} ^^{kinds: of value: in defining units of measure} ^^{units of measure: defining: with named parts} ^^{defining: units of measure with parts: with named parts} ^^{(< >), for defining parts of units of measure+sourcepart+} ^^{punctuation: angle brackets, for defining parts of units of measure}

The Ordnance Survey National Grid reference system (OSGB) was developed in 1936 for the great retriangulation, which led to the building of many concrete pillars on British hilltops and to today's maps. The full range of values is enormous, since OSGB can specify any point in the British Isles to an accuracy of 1m. Fortunately, we only want to use positions in the town of Oxford, which sits fully inside a modest rectangular portion of square `SP`. So:

	{*}"As The Crow Flies To Iffley Lock"

	Length is a kind of value.
	1.0m specifies a length.
	1.0km specifies a length scaled up by 1000.
	Area is a kind of value.
	1.0 sq m specifies an area.
	A length times a length specifies an area.

	Grid reference is a kind of value.
	SP <easting> <northing> specifies a grid reference with parts
		easting (45000 to 54999, corresponding to lengths) and
		northing (5 digits, 3000 to 8999, corresponding to lengths).

	A room has a grid reference called map position.

	Radcliffe Camera is a room with map position SP 51495 06392.
	Queen's Lane Coffee House is a room with map position SP 51735 06319.
	Iffley Lock is a room with map position SP 52460 03628.
	Wytham Woods is a room with map position SP 46227 08076.
	St Hugh's College is a room with map position SP 50825 07750.

In a reference like `SP 51495 06392`, the two five-digit numbers are called "easting" and "northing", and are in effect x- and y-coordinates measured in meters. (Note that these two parts of the notation are `corresponding to lengths`, and `length` uses real arithmetic, but the conversions are all automatic.) So we can perform some arithmetic:

	{**}To decide what length is the grid distance from (GR1 - grid reference) to (GR2 - grid reference):
		let 𝚫n be the northing part of GR1 minus the northing part of GR2;
		let 𝚫e be the easting part of GR1 minus the easting part of GR2;
		let D be the real square root of ((𝚫e times 𝚫e) plus (𝚫n times 𝚫n));
		decide on D.

	To decide what length is the distance as the crow flies from (R1 - room) to (R2 - room):
		let GR1 be the map position of R1;
		let GR2 be the map position of R2;
		decide on the grid distance from GR1 to GR2.

And now, for example, `northing part of SP 51014 07322` is the length `7.322km`, while `distance as the crow flies from the Radcliffe Camera to Queen's Lane Coffee House` is `250.85654m`.

This accuracy is all a little spurious due to the curvature of the earth and the
difficulty of deciding which table at the Queen's Lane Coffee House defines its
position, and so on, but it's right to within, let's say, 5m.

	{**}Visiting is an action applying to one grid reference.

	Check visiting:
		let X be the grid reference understood;
		let D be the grid distance from the map position of the location of the player to X;
		if D < 5m, say "You're there already, near enough." instead.

	Carry out visiting:
		let X be the grid reference understood;
		let D be the grid distance from the map position of the location of the player to X;
		say "You walk [D] to [X]";
		let the closest room be a room;
		let the closest approach be -1m;
		repeat with R running through rooms which are not the location of the actor:
			let D be the grid distance from the X to the map position of R;
			if the closest approach < 0m or the closest approach > D:
				now the closest approach is D;
				now the closest room is R;
		if the closest approach < 5m:
			say ", which takes you neatly to...";
		otherwise:
			say ", but there's nothing much there, so you sidle a further [closest approach] over to [the closest room] instead, at [map position of the closest room].";
		now the actor is in the closest room.

	Understand "visit [grid reference]" as visiting.

	Test me with "visit SP 51014 07322 / visit SP 51735 06319 / visit SP 51735 06319".

Which produces:

	> VISIT SP 51014 07322
	You walk 7.40594km to SP 51014 07322, but there's nothing much there, so you
	sidle a further 467.87283m over to St Hugh's College instead, at SP 50825 07750.

	St Hugh's College

	> VISIT SP 51735 06319
	You walk 1.69584km to SP 51735 06319, which takes you neatly to...

	Queen's Lane Coffee House

	> VISIT SP 51735 06319
	You're there already, near enough.

Example: * Aspect
Location: Understanding things by their properties
RecipeLocation: Televisions and Radios
Index: Understanding units as part of the name of a thing
Description: Understanding aspect ratios (a unit) in the names of televisions.
For: Z-Machine

^^{understanding: properties as describing things} ^^{understanding: things: by properties} ^^{properties: understanding things by properties} ^^{units of measure: understanding things by}

Named properties are not the only kind that Inform is able to understand referring to an object. We can also use unit and number properties to distinguish things from one another, as here, where televisions have aspect ratios:

	{*}"Aspect"
	
	An aspect ratio is a kind of value. 16:9 specifies an aspect ratio.
	
	A television is a kind of device. A television has an aspect ratio. Understand the aspect ratio property as referring to a television. Understand "European standard" as 16:9.
	
	The Office is a room.
	
	The widescreen TV is a television in the Office. The fifties TV is a television in the Office. The widescreen TV is 16:9. The fifties TV is 4:3.
	
	Test me with "examine european standard tv / x 16:9 tv / x 4:3 tv".


Example: * Bad Hair Day
Location: Instead rules
RecipeLocation: Characterisation
Index: Examining the player
Description: Change the player's appearance in response to ``EXAMINE ME``.
For: Z-Machine

^^{examining+action+: the player}

	{*}"Bad Hair Day"
	
	The Foyer is a room. "A mirror hangs over the table, tempting you to check your appearance before going in with all the others."
	
	Instead of examining the player:
		say "Oh, stop fussing. You look fine."
	
	Test me with "examine me".


Example: * Baedeker
Location: Titling and abbreviation
RecipeLocation: Publishing
Index: Producing an EPS floorplan
Description: Creating a floorplan of the cathedral using the locations from previous examples.
For: Z-Machine

^^{index map: customising for release} ^^{materials folder: map}

If our map is largely or entirely set inside a single building, we might want to produce something that resembles a floorplan. It's possible to do this with a little tweaking, like so:

	{*}"Baedeker"
	
	Dome is a room. North of Dome is North Chapel. South of the Dome is South Chapel. West of the Dome is Western End. Quiet Corner is northwest of the Dome, north of Western End, and west of North Chapel. Loud Corner is east of North Chapel, northeast of Dome, and north of Eastern End. Eastern End is north of Dim Corner and east of Dome. Dim Corner is southeast of Dome and east of South Chapel. Ruined Corner is southwest of Dome, west of South Chapel, and south of Western End.
	
	The church door is east of Eastern End and west of the Courtyard. The church door is a door.
	
	Index map with
		room-shape set to "square" and
		room-size set to 60 and
		room-name-size set to 9 and
		room-name-length set to 13 and
		route-thickness set to 20 and
		room-outline set to off and
		map-outline set to off and
		route-colour set to "White" and
		room-colour set to "White" and
		room-shape of Dome set to "circle" and
		room-size of Dome set to 80 and
		EPS file.

Now we have a map made of white lines and boxes over a white background, which is not very exciting. If, however, we put a layer of black under this and slightly adjust the room shapes (using an image editor such as Adobe Illustrator), we can produce something that plausibly resembles a floorplan or museum map, like so:

  ![Sophia](doc_images/Sophia.jpg)

Example: *** Ballpark
Location: Text with numbers
RecipeLocation: Varying What Is Written
Index: Saying a number in round numbers
Description: A new `to say` definition which allows the author to say `"[a number in round numbers]"` and get verbal descriptions like ``a couple of`` or ``a few`` as a result.
For: Z-Machine

^^{text substitutions: numbers} ^^{numbers: displaying approximations}

Sometimes it is more sensible to describe numbers roughly than in exact terms. For instance, we might want to have our player perceive ``many people`` rather than ``forty-two people`` on entering a room. To achieve this, we might write our own `to say` phrase.

	{*}"Ballpark"
	
	To say (count - a number) in round numbers:
		repeat through the Table of Numerical Approximation:
			if count is less than threshold entry:
				say "[approximation entry]";
				rule succeeds.

[Phrases] will be explained more thoroughly in a later chapter, but as we have already seen in the examples, we can make a `To say...` phrase that will allow us to create our own text substitutions. In this case, we are going to replace the specific number with a vaguer one chosen from a chart, so:

	{**}Table of Numerical Approximation
	threshold	approximation
	1	"no"
	2	"one"
	3	"a couple of"
	6	"a few"
	11	"some"
	21	"many"
	1000	"lots and lots of"

The idea here is that we will work our way through the table until we hit a line where the threshold number is higher than the number we want to express, and then print that output: so if we have less than one item, we'll print ``no``; if we have more than none but less than two, we'll print ``one``; if we have less than three, we'll print ``a couple of``; if we have three, four, or five (but not six), we'll print ``a few.``

	{**}A room has a number called the population. The population of a room is usually 0. The description of a room is usually "You observe [population of the location in round numbers] [if population of the location is 1]person [otherwise]people [end if]here.".
	
	The Stadium is a room. The Hot Dog Stand is west of the Stadium. The Women's Restroom is south of the Stadium.
	
	The population of the Stadium is 500. The population of the Hot Dog Stand is 3. The population of the Restroom is 750.
	
	Test me with "w / e / s".


Example: *** Baritone, Bass
Location: Understanding values
RecipeLocation: Traits Determined By the Player
Index: Allowing the player to describe the main character before starting play
Description: Letting the player pick a vocal range (or perhaps other characteristics) before starting play.
For: Z-Machine

^^{reading a command+activity+: to extract a kind of value} ^^{querying the player: for a kind of value} ^^{asking the player: for a kind of value} ^^{values: kinds of value: asking the player for} ^^{kinds: of value: asking the player for}

The `reading a command` activity is rather advanced; for the moment, what we need to understand is that we're intervening in commands at the start of play and insisting that the player's first instruction to the game consist of a choice of vocal range. After that point, it will be set and play will proceed as normal.

	{*}"Baritone, Bass"
	
	Getting Started is a room.

	Vocal range is a kind of value. The vocal ranges are soprano, mezzosoprano, contralto, countertenor, tenor, baritone, bass, and unknown.

	A person has a vocal range. The vocal range of the player is unknown.

	When play begins:
		now the command prompt is "Please choose a vocal range for your character. >".

	After reading a command when the vocal range of the player is unknown:
		if the player's command includes "[vocal range]":
			now the vocal range of the player is the vocal range understood;
			if the vocal range of the player is unknown:
				say "This story requires a selection of vocal range. [run paragraph on]";
				reject the player's command;
			say "[line break]Thank you. We now begin...";
			now the command prompt is ">";
			move the player to Sandy Beach;
			reject the player's command;
		otherwise:
			say "Sorry, we're not ready to go on yet. [run paragraph on]";
			reject the player's command.

	Sandy Beach is a room.

	Singing is an action applying to nothing. Understand "sing" as singing.

	Instead of singing:
		say "You sound off with a glorious [vocal range of the player]!"

If we had a whole series of things to ask the player about, we might define a whole series of kinds of value:

	The hairstyles are quiffed, beehive, bangs...

and use a `construction stage` variable to keep track of the current stage of character-construction, as in

	After reading a command when the current construction stage is choosing a hairstyle:
		...

Example: *** Barter Barter
Location: Check rules for actions by other people
RecipeLocation: Barter and Exchange
Index: GIVE action for other characters
Description: Allowing characters other than the player to give objects to one another, accounting for the possibility that some items may not be desired by the intended recipients.
For: Z-Machine

^^{giving it to+action+: for other characters}
^^{characters (people): trading items with}

By default, if we make no modifications, telling one player to give something to another will fail, even if persuasion succeeds. This is because the default behaviour of the ``GIVE`` command is interrupted by the `block giving rule` – since in many cases we do not want people to exchange objects freely.

However, suppose that we do want characters to be able to exchange articles freely: we allow persuasion to succeed and turn off the `block giving rule`.

	{*}"Barter Barter"
	
	The block giving rule is not listed in the check giving it to rules.
	
	A persuasion rule for asking people to try giving: persuasion succeeds.
	
	The Trading Post is a room.
	
	Meriwether Lewis is a man in the Trading Post. He carries a fluffy handmade quilt and a bag of beans. The beans are edible.
	
	William Clark is a man in the Trading Post. He carries leather slippers, a journal, and a loaf of bread. The bread is edible. The slippers are wearable.
	
	Instead of examining someone:
		say "[The noun] is carrying [the list of things carried by the noun]."

And now we might want to implement a way to keep track of whether the recipient character wants what's being offered:

	{**}Check someone trying giving something to someone (this is the sneering refusal rule):
		if the second noun dislikes the noun, stop the action.
	
	Unsuccessful attempt by someone trying doing something:
		if the reason the action failed is the sneering refusal rule, say "'Would you care for [the noun]?' [the person asked] asks solicitously of [the second noun].
	
	But [the second noun] refuses [the noun] disdainfully.";
		otherwise say "[The person asked] just appears bewildered by this improbable instruction."
	
	Distaste relates one person to various things. The verb to dislike means the distaste relation.
	
	Clark dislikes the beans. Lewis dislikes the bread.

Since we've defined this as a relation, we could change what the characters like and dislike during the course of the game, freely; for instance, characters might grow hungry and suddenly like all the edible articles.

	{**}Test me with "x lewis / x clark / clark, give the slippers to lewis / clark, give the bread to lewis".


Example: ** Barter Barter Barter
Location: Flow markers
RecipeLocation: The Flow of Conversation
Index: Dialogue, sequences expanding on an existing verb
Description: Using the dialogue system to create reusable dialogue sequences in which the player can negotiate a complex trade.

^^{characters (people): trading items with}
^^{flow markers} ^^{dialogue beats: flow markers}

In this expansion of Barter Barter, we use the dialogue system to provide the player with a menu-based way to trade objects with characters, including bargains that depend on characters' particular preferences and the relative value of the items offered.

	{*}"Barter Barter Barter"
	
	Chapter 1 - Setting
	
	The Trading Post is a room.
	
	Meriwether Lewis is a man in the Trading Post. He carries a fluffy handmade quilt and a bag of beans. The beans are edible.
	
	William Clark is a man in the Trading Post. He carries leather slippers, a journal, and a loaf of bread. The bread is edible. The slippers are wearable.
	
	The player carries an edible thing called a sandwich. The player carries a wearable thing called a hat. The player carries a wearable thing called a silver bracelet.
	
	Instead of examining someone: 
		say "[The noun] is carrying [the list of things carried by the noun]."
		
	Distaste relates one person to various things. The verb to dislike means the distaste relation.
	
	Clark dislikes the beans and the hat. Lewis dislikes the bread and the sandwich.
	
	Test me with "buy quilt / 1 / 1 / buy journal / 1".

We want to make the existing, but normally blocked, `thinking` and `giving` actions more substantial:

	{**}Chapter 2 - Idling moves
	
	The block thinking rule is not listed in any rulebook.
	The block giving rule is not listed in any rulebook.
	
	Report Lewis thinking:
		say "[Lewis] [one of]thinks for a minute[or]strokes his chin[or]mulls it over[at random]." instead.
	
Now for some actions which will handle the buying process.

	{**}Chapter 3 - Content

	Section 1 - Bartering basics
	
	Offer list is a list of things that varies.
	Acceptance list is a list of things that varies.
	The gift is a thing that varies.
	The goal item is a thing that varies.
	
	The barterer is a person that varies;
	
	Instead of buying something which is carried by someone:
		now the offer list is { };
		now the acceptance list is { };
		repeat with item running through things carried by the player:
			add item to offer list, if absent;
		now the barterer is the holder of the noun;
		now the goal item is the noun;
		perform the item purchasing beat instead.
		
	Refusing is an action applying to one thing.
	
	Carry out an actor refusing something:
		remove the noun from the offer list, if present.
		
	Partially accepting is an action applying to one thing.
	
	Carry out an actor partially accepting something:
		add the noun to the acceptance list, if absent;
		remove the noun from the offer list, if present.
		
	Accepting is an action applying to one thing.
	
	Carry out an actor accepting something:
		add the noun to the acceptance list, if absent;
		remove the noun from the offer list, if present;
		repeat with item running through the acceptance list:
			now the actor carries the item;
	
	Report an actor accepting something:
		say "You hand [the actor] [the acceptance list with definite articles].";
		now the acceptance list is { } instead.

To keep matters simple, we'll say that food items can be exchanged for one thing but that everything else is worth two things. In the wilderness, it's a seller's market. But if the barterer positively dislikes the item on sale, he'll let it go at any price.

	{**}Section 2 - Pricing
	
	To decide whether the total offer satisfies:
		if the barterer dislikes the goal item:
			yes;
		let proposed value be 0;
		repeat with item running through acceptance list:
			if item is edible:
				increase proposed value by 1;
			else:
				increase proposed value by 2;
		if gift is edible:
			increase proposed value by 1;
		else:
			increase proposed value by 2;
		let proposed cost be 0;
		if the goal item is edible:
			now proposed cost is 1;
		else:
			now proposed cost is 2;
		if proposed value is less than proposed cost:
			no;
		yes.

So here is the dialogue, where we make good use of action-based choices and flow markers. Note that the `offering beat` can flow into the `assessing beat` _and vice versa_, so we ought to be a little worried about the possibility of an endless regress. But it seems very unlikely that the barterers will get 20 deep in their negotiations. We could keep a count to prevent further wrangling at that point, but for the sake of simplicity this example doesn't do that.

	{**}Section 3 - Details (dialogue)
	
	(This is the item purchasing beat. Fully recurring.)
	
	Player: "'I'd like to buy [the noun],' you say."
	
	Barterer: "'What will you give me for it?' asks [the holder of the noun]." 
	
		-> perform the offering beat
		
	
	(This is the offering beat. Fully recurring.)
	
	-- (if the number of entries in the offer list is greater than 0) "Offer [the entry 1 in the offer list]"
	
		Player (before the barterer thinking; now the gift is entry 1 in the offer list): "'Can I offer you [the entry 1 in the offer list]?' you suggest."
	
		-> perform the assessing beat
		
		-> stop
	
	-- (if the number of entries in the offer list is greater than 1) "Offer [the entry 2 in the offer list]"
	
		Player (before the barterer thinking; now the gift is entry 2 in the offer list): "'How about [the entry 2 in the offer list]?' you ask."
	
		-> perform the assessing beat
		
		-> stop
	
	-- (if the number of entries in the offer list is greater than 2) "Offer [the entry 3 in the offer list]"
	
		Player (before the barterer thinking; now the gift is entry 3 in the offer list): "'I do have [the entry 3 in the offer list], if you want that.' you suggest."
	
		-> perform the assessing beat
		
		-> stop
		
	-- "Give up"
	
		Player: "'I guess I don't have what you need,' you say."
		
		Barterer: "'Apparently not,' says [the barterer] cheerfully. '[if the number of entries in the acceptance list is greater than 0]I guess you can hold on to [the acceptance list] for now, but[else]Feel[end if] feel free to come back later.'"
		
		-> stop
			
	
	(This is the assessing beat. Fully recurring.)
	
	Barterer (if the barterer dislikes the gift; after refusing gift): "'No thanks,' says [the Barterer]. 'Got anything else good?'"
	
		-> perform the offering beat
		
		-> stop
	
	Barterer (if the total offer satisfies; before accepting the gift): "'Sold!' says [the barterer]."
		
		Player (after the barterer giving the goal item to the player): "'Why, thank you,' you say."
		
		-> stop
	
	Barterer (after partially accepting gift): "'I'll take that in partial payment, but [the gift] isn't worth as much to me as [the goal item]. Got anything else good?'"
	
		-> perform the offering beat
		
		-> stop

Example: * Battle of Ridgefield
Location: Printing the player's obituary
RecipeLocation: Ending The Story
Index: Death message replaced
Description: Completely replacing the endgame text and stopping the game without giving the player a chance to restart or restore.
For: Z-Machine

^^{end of story: not offering final question options}
^^{death: not offering final question options}
^^{losing the story: not offering final question options}

Occasionally, a piece of IF is sufficiently serious that it feels bathetic to offer the player the usual restore-restart-undo-quit options at the end. The following would replace ``*** You have died ***`` with a centered epitaph, then quit the game when the player hits a key.

This example relies on a standard extension to avoid any fancy programming:

	{*}"Battle of Ridgefield"
	
	Include Basic Screen Effects by Emily Short.
	
	Ridgefield is a room.
	
	Instead of doing something when the turn count is greater than 1: say "Alas, you no longer have the strength."; end the story.
	
	Rule for printing the player's obituary:
		say paragraph break;
		center "In defense of American Independence";
		center "at the Battle of Ridgefield, April 27, 1777,";
		center "died Eight Patriots who were laid in this ground,";
		center "Companioned by Sixteen British Soldiers,";
		center "Living, their enemies,";
		center "Dying, their guests";
		say paragraph break;
		wait for any key;
		stop game abruptly;
		rule succeeds.


Example: * Bay Leaves and Honey Wine
Location: Titling and abbreviation
RecipeLocation: Publishing
Index: Producing an EPS map of Greece
Description: Creating a map of Greece using the locations from previous examples.
For: Z-Machine

^^{index map: customising for release} ^^{materials folder: map}

The map-maker can be used in quite versatile ways, in short; though the default is a schematic line-and-box affair, that is hardly the only option. While the EPS created is not always the result of our dreams, Inform usually can be made to do most of the hard and boring part, leaving the author to do only a bit of aesthetic touchup.

In many previous examples, we have sent hapless deities wandering around a map of Greece; we might like to chart that for ourselves, in a semi-realistic fashion. So:

	{*}"Bay Leaves and Honey Wine"
	
	Corinth is a room. Athens is east of Corinth. Epidaurus is southeast of Corinth and east of Mycenae. Mycenae is south of Corinth. Olympia is west of Mycenae. Argos is south of Mycenae. Thebes is northwest of Athens. Pylos is south of Olympia. Sparta is east of Pylos and south of Argos. Delphi is northwest of Thebes.
	
	Index map with an EPS file and
		room-size set to 8,
		map-outline set to off,
		room-name-offset set to 40&-40,
		room-outline set to off,
		room-colour set to "White",
		route-colour set to "White",
		room-name-colour set to "White",
		room-name-length set to 25,
		room-shape set to "circle".

This produces a line-and-dot map, where the names of rooms do not appear inside the city-circles, but rather (thanks to `room-name-offset`) off to one side. We specify a long room-name-length because we want all the names of the cities spelled out in full; and we make all the elements white because we intend to place them over a black background layer.

We can then superimpose this on a vector map of Greece and tweak the exact positions of cities a little by hand (in Adobe Illustrator, as it happens, but other programs would also allow this level of editing). The result:

  ![Greece](doc_images/Greece.jpg)

Example: * Beachfront
Location: In the presence of, and when
RecipeLocation: Looking Under and Hiding
Index: SEARCHing for an item which moves into play
Description: An item that the player can't interact with until they have found it by searching the scenery.
For: Z-Machine

^^{searching+action+} ^^{hiding things: until searched for}

Suppose we have our player, a detective, searching for evidence; we don't want them to be able to use this evidence until they have performed the action that reveals it, but after that it should be visible in the room when they look.

A simple way to do this is to start the object – an envelope, in this scenario – out of play, and only move it into the location when the player looks for it:

	{*}"Beachfront"
	
	The Stuffy Office is a room. "The windows are closed, making the sultry air even more unbearable. A narrow slice of Caribbean blue is visible between the scuba gear rental shop and the recreated 17th century pirate tavern.
	
	The office is cheerfully furnished with wicker chairs and white curtains, but the tropical decorating scheme stopped at the desk, which is heavy oak and absolutely covered with papers."
	
	The heavy oak desk is a supporter in the stuffy office. It is scenery. Understand "paperwork" as the desk.
	
	The creamy envelope is an openable container. The description is "There is no return address on the outside of the envelope, just the address of the Doctor's office -- but the legs of the capital A are rubbed down in a characteristic way, and the top of every R is open. There's no question that it comes from the same typewriter as the blackmail note." In the envelope is a letter. The envelope can be found or lost. The envelope is lost.
	
	Instead of searching the desk when the envelope is lost:
		now the envelope is found;
		say "You rifle through the piles of bills and notices; invitations to conventions; advertisements for high-end prescription drugs; pink carbon sheets bearing patients['] names and medical identification numbers in spidery, elderly handwriting. Almost at the bottom of the heap, you find what you were looking for: a creamy envelope with the address typed.";
		move the envelope to the desk.

Here we've changed the property of the envelope to keep track of the fact that it has been found, so that if the player tries again, they won't find anything more.

	{**}Instead of searching the desk:
		say "Further investigation of the desk reveals nothing else suspicious."

Notice that we have two rules that apply to `searching the desk`, but one of them has a more specific set of parameters (`when the envelope is lost`). This means that Inform will consult that rule first and use it if it applies; it will only carry out our plain vanilla `instead of searching the desk` rule when the more restricted rule is not relevant.

	{**}Test me with "x envelope / x desk / search desk / look / get envelope / x envelope".


Example: * Bee Chambers
Location: Now...
RecipeLocation: Map
Index: Maze with randomised room links
Description: A maze with directions between rooms randomised at the start of play.
For: Z-Machine

^^{mazes (implementing): with randomised room links}

Mazes are a traditional element of interactive fiction, often consisting of apparently identical rooms with exits that do not work reciprocally and which cause confusion.

The methods of mapping mazes are now fairly well understood and mazes themselves tend to be regarded as tiresome rather than enjoyable by a large portion of the playing audience. However, if we did want to ignore the common wisdom and create a maze, randomly generated at the start of play, here would be one way to go about it:

	{*}"Maze of Gloom"
	
	A Bee Chamber is a kind of room. The printed name of a Bee Chamber is usually "Hexagonal Room". The description of a Bee Chamber is usually "Waxy, translucent walls surround you on six sides; the floor and ceiling are made of the same material, gently uneven. There are exits in every direction, cut into the faces or the corners."
	
	Bee1, Bee2, Bee3, Bee4, Bee5, Bee6, Bee7, Bee8, Bee9, and Bee10 are Bee Chambers.
	
	When play begins:
		now right hand status line is "[number of visited rooms]/[number of rooms]";
		repeat with place running through Bee Chambers:
			now a random Bee Chamber is mapped north of place;
			now a random Bee Chamber is mapped northwest of place;
			now a random Bee Chamber is mapped west of place;
			now a random Bee Chamber is mapped southwest of place;
			now a random Bee Chamber is mapped south of place;
			now a random Bee Chamber is mapped southeast of place;
			now a random Bee Chamber is mapped east of place;
			now a random Bee Chamber is mapped northeast of place;
			now a random Bee Chamber is mapped above place;
			now a random Bee Chamber is mapped below place;
			now a random Bee Chamber is mapped inside place;
			now a random Bee Chamber is mapped outside place.
	
	Test me with "in / out / up / down / n / ne / nw / e / w / sw / se / s".


Example: ** Beekeeper's Apprentice
Location: Line breaks and paragraph breaks
RecipeLocation: Examining
Index: Examining everything at once
Description: Making the ``SEARCH`` command examine all the scenery in the current location.
For: Z-Machine

^^{examining+action+: everything at once}

We have to create a suitable action and say what it does, and to repeat what we do through all the scenery items. That needs material from subsequent chapters, but is quite ordinary Inform all the same:

	{*}"Beekeeper's Apprentice"
	
	Studying the vicinity is an action applying to nothing.
	
	Report studying the vicinity:
		if the location does not contain something which is scenery:
			say "There's little of interest in the [location]." instead;
		repeat with point of interest running through scenery in the location:
			say "[point of interest]: [run paragraph on]";
			try examining the point of interest.
	
	Understand "search" as studying the vicinity.
	
	The Yard is a room.
	
	The hive and the honey are scenery things in the Yard. The description of the hive is "The honeycombed hive is all around you, thrumming with life." The description of the honey is "Wax-sealed honey has been cached in many of the hexagonal nurseries."
	
	Test me with "search".

The reason for this example is to show the use of saying `"[run paragraph on]"`. It means we have output such as:

	> SEARCH
	hive: The honeycombed hive is all around you, thrumming with life.

	honey: Wax-sealed honey has been cached in many of the hexagonal nurseries.

Without the running on, the labels ``hive:`` and ``honey:`` would be separated from the descriptions following them, which would look a little odd.


Example: * Being Peter
Location: Named outcomes
RecipeLocation: Character Emotion
Index: Attitude rules
Description: A set of rules determining the attitude a character will take when asked about certain topics.
For: Z-Machine

^^{rulebooks: outcomes} ^^{default outcome of a rulebook} ^^{|no outcome}

Let's say that we're implementing a particularly irrational and volatile character. Some of the time she remains composed; some of the time she reacts with unexpected vehemence for reasons only partly related to what was said.

Moreover, her responses are divided between successful and failing outcomes, where success indicates that she's not too upset and failure means that she is distraught; we use this to determine how the rest of the room reacts.

	{*}"Being Peter"
	
	The Drawing Room is a room. "The company is assembled here for champagne. Most of it, anyway: Mary is on the phone to her babysitter, Roger is keeping her anxious company, and Carol doesn't drink. But everyone else."
	
	Maggie is a woman in the Drawing Room.
	
	The player wears a top hat.
	
	Quizzing it about is an action applying to one thing and one visible thing. Understand "ask [someone] about [any thing]" as quizzing it about.
	
	Instead of quizzing Maggie about something:
		follow the attitude rules;
		say "Everyone waits to see what the reaction will be: [outcome of the rulebook].";
		if rule succeeded, say "There is general relief.";
		otherwise say "Everyone is pointedly silent."
	
	The attitude rules are a rulebook. The attitude rules have outcomes she stays calm (no outcome - default), she gets angry (failure), she has a stroke (failure), she is only mildly annoyed (success), and she is elated (success).

Here we want Inform to consult every appropriate attitude rule until it gets to some answer; if an attitude rule does not provide a result, the default 'no outcome' will mean that we go on to the next rule, and so on.

	{**}A subject is a kind of thing. income, love life, and children are subjects.
	
	An attitude rule for quizzing Maggie about love life:
		she gets angry.
	
	An attitude rule:
		if the player wears the top hat, she gets angry.

Now, as we saw, the "no outcome" result will never be returned and printed as Maggie's reaction, precisely because it is "no outcome". Therefore, we provide a final attitude rule which will give her a default response to all statements:

	{**}The last attitude rule:
		she is only mildly annoyed.
	
	Test me with "ask maggie about love / ask maggie about income / take off hat / ask maggie about income".

There are plenty of contexts where we might want named outcomes for clarity but not want to print the results literally afterward.


Example: * Being Prepared
Location: Assemblies and body parts
RecipeLocation: Clothing
Index: Pocket added to every jacket
Description: A kind for jackets, which always includes a container called a pocket.
For: Z-Machine

^^{assemblies} ^^{things+kind+: parts of} ^^{names: for things created in assemblies}

	{*}"Being Prepared"
	
	A jacket is a kind of thing. A jacket is always wearable.
	
	A pocket is a kind of container. A pocket is part of every jacket. The carrying capacity of a pocket is always 2.
	
	After examining a jacket:
		let target be a random pocket which is part of the noun;
		say "[The target] contains [a list of things in the target]."

Now we've created the rules that will govern any specific jackets we might happen to put in our game: each one will always have one pocket, which will be able to contain no more than two things. The description of `a list of things` is text with a list, which we will learn about further in a few sections.

Next we might want to create the environment and an actual example of the jacket kind:

	{**}Tent is a room. "A dome made of two flexible rods and a lot of bright green ripstop nylon. It bills itself as a one-man tent, but you'd call it a two-dwarf tent: there is no way to arrange yourself on its square floor so that you can stretch out completely."
	
	The hoodie is a jacket. "Your hoodie is balled up in the corner." The description of the hoodie is "Both elbows are stained from yesterday's entrenching project."
	
	The hoodie's pocket contains a Swiss army knife and a folded map. The hoodie is in the Tent.

Notice that, since Inform has created a pocket for the hoodie, we can now refer to it by name in our source, giving it any additional properties we need to define. Here we simply put a few items into it.

	{**}The player wears a whistle. The description of the whistle is "To frighten bears."
	
	Test me with "x hoodie / get hoodie / get knife / get map / i / put hoodie in pocket / put whistle in pocket / put map in pocket / put knife in pocket / i".

Notice that Inform automatically refuses to put the hoodie into its own pocket: as a default, a container cannot contain something of which it is itself a part.


Example: * Belfry
Location: Articles and proper names
RecipeLocation: Getting Acquainted
Index: Characters and objects with titles and special articles
Description: You can see a bat, a bell, some woodworm, William Snelson, the sexton's wife, a bellringer and your local vicar here.
For: Z-Machine

^^{characters (people): with titles and special articles} ^^{things+kind+: with special articles}

	{*}"Belfry"
	
	The Belfry is a room. A bat is in the Belfry. The bell is in the Belfry. Some woodworm are in the Belfry. A man called William Snelson is in the Belfry. A woman called the sexton's wife is in the Belfry. A man called a bellringer is in the Belfry.
	
	In the Belfry is a man called the vicar. The indefinite article of the vicar is "your local".
	
	Test me with "look".


Example: * Beneath the Surface
Location: Defining new prepositions
RecipeLocation: Looking Under and Hiding
Index: Hiding things under other things
Description: An "underlying" relation which adds to the world model the idea of objects hidden under other objects.
For: Z-Machine

^^{prepositions, for sentence verbs} ^^{defining: prepositions for relations} ^^{sentence verbs: defining for relations with prepositions}
^^{hiding things: under other things}

The standard world model provides for the idea of containers and supporters, but this is not the only way that objects can relate to one another in the real world. Here we try adding the idea of concealment beneath another object:

	{*}"Beneath the Surface"
	
	Section 1 - In Which our Terms are Defined
	
	Underlying relates various things to one thing. The verb to underlie means the underlying relation. The verb to be under means the underlying relation. The verb to be beneath means the underlying relation.
	
	Instead of looking under a thing which is underlaid by something (called the lost object):
		say "You find [the list of things which underlie the noun]!";
		now every thing which underlies the noun is carried by the player;
		now every thing which underlies the noun does not underlie the noun.
	
	Hiding it under is an action applying to one carried thing and one thing. Understand "put [something preferably held] under [something]" as hiding it under. Understand "hide [something preferably held] under [something]" as hiding it under. Understand the commands "shove" and "conceal" and "stick" as "hide".
	
	Check hiding it under:
		if the second noun is not fixed in place, say "[The second noun] wouldn't be a very effective place of concealment." instead.
	
	Carry out hiding it under:
		now the noun is nowhere;
		now the noun underlies the second noun.
	
	Report hiding it under:
		say "You shove [the noun] out of sight beneath [the second noun]."
	
	Section 2 - In Which They are Put To Use
	
	The Room of Hidden Objects is a room. It contains a sofa, an easy chair, and a rug. The sofa supports a lime-green pillow and an innocent-looking Chinese finger toy. The rug is fixed in place. The chair is a supporter.
	
	A treasure map underlies the easy chair. A skeleton is beneath the sofa. A blueprint of Atlantis, a lexicon of Linear A, and the key to Jimmy Hoffa's Mausoleum are under the rug.
	
	Test me with "look under the sofa / look under the rug / look under the easy chair / hide lexicon under rug".


Example: * Beverage Service
Location: Removing things from play
RecipeLocation: Liquids
Index: DRINKing a potion which then goes away
Description: A potion that the player can drink.
For: Z-Machine

^^{drinking+action+: a potion which then goes away}

Some kinds of game objects – food, for instance – can only sensibly be used once, and should then be destroyed. The ``EAT`` command already implements this, but suppose we also had a category of drinkable potions:

	{*}"Beverage Service"
	
	A potion is a kind of thing. The sparkly blue potion is a potion carried by the player.
	
	Level 3 is a room.
	
	Instead of drinking a potion (called the drink):
		now the drink is nowhere;
		say "You quaff [the drink]. It goes down beautifully."
	
	Test me with "drink sparkly / i".


Example: ** Bibliophilia
Location: Context: understanding when
RecipeLocation: Reading Matter
Index: Bookshelf with numerous books
Description: A bookshelf with a number of books, where the player's command to examine something will be interpreted as an attempt to look up titles if the bookshelf is present, but otherwise given the usual response.
For: Z-Machine

^^{books (implementing): bookshelf with numerous books}

Suppose we want a bookshelf with a very large number of books on it. They aren't to be taken or carried around in the game, but they should be mentioned, and the player should be allowed to look them up by name. Furthermore, the player's attempts to examine something unrecognised should be understood as an attempt to look up a title – but only when the player is in the presence of the books. The rest of the time such requests should be rejected in the usual way.

	{*}"Bibliophilia"
	
	The Graduate Lounge is a room. "Shabby sofas; plastic cups remaining from the afternoon's pre-lecture espresso; a collection of Xena and Hercules figurines posed for ironic effect. It's somewhat depressing at this hour, when everyone has gone home."
	
	The Classics Reading Room is south of the Lounge. "Not as large a collection as the one in the Library, but it contains copies of everything really essential for reference."
	
	Understand "examine [text]" as examining as a book when the player is in the Reading Room. Understand "look up [text]" as examining as a book when the player is in the Reading Room.
	
	Examining as a book is an action applying to one topic.
	
	Carry out examining as a book:
		say "You can't find any such text."
	
	Instead of examining as a book a topic listed in the Table of Book Titles:
		say "[description entry][paragraph break]"
	
	Table of Book Titles
	topic	title	description
	"Reading Greek Death" or "reading/greek/death" or "greek death"	"Reading Greek Death"	"A dense orange paperback treatise on the development of Greek eschatology."
	"TAPA/Transactions/134-2"	"TAPA 134-2"	"Transactions of the American Philological Association from 2004."
	"Oxford Classical Dictionary" or "OCD/dictionary/classical/oxford"	"Oxford Classical Dictionary"	"A hefty reference with short articles on everything from Greek meter to ancient cosmetics."
	"Collected Dialogues of Plato" or "Plato/dialogues/hamilton/cairns"	"Collected Dialogues of Plato"	"All the Platonic dialogues -- some, admittedly, in rather tired translations -- but still a useful single volume, ed. Edith Hamilton and Huntington Cairns."
	"Adobe Illustrator CS User Guide" or "user guide" or "adobe illustrator" or "adobe/illustrator/cs/user/guide"	"Adobe Illustrator CS User Guide"	"Hello, how did this get here? A suspiciously familiar name is scribbled inside the front cover..."
	
	Some books are scenery in the Reading Room. Understand "copies" or "book" or "shelf" or "shelves" as the books. Instead of examining the books:
		choose a random row in the Table of Book Titles;
		say "You scan the shelves and notice, among others, a volume entitled [italic type][title entry][roman type]."
	
	Test me with "south / examine ocd / examine books / examine books / examine plato / n / x hercules / s / x hercules".

Now if we type ``X HERCULES`` in the Lounge, we will get

	> X HERCULES
	You can't see any such thing.

thanks to our somewhat slovenly implementation of the Lounge scenery; but in the Reading Room,

	> X HERCULES
	You can't find any such text.

In practice we might also want to extend our coverage somewhat to handle a case where the player tried to take books from the bookshelf: currently that would not be understood.

Example: * Bic
Location: Descriptions
RecipeLocation: Testing
Index: Checking for missed properties
Description: Testing to make sure that all objects have been given descriptions.
For: Z-Machine

^^{properties: checking for missing} ^^{descriptions (displayed): checking for missing} ^^{|not for release}

It may occasionally be useful to check whether all objects in our game have a given property. Here we have a `not for release` section that will run at the start of the game and alert us to any objects lacking description:

	{*}"Bic"
	
	Section 1 - Testing descriptions - Not for release
	
	When play begins (this is the run property checks at the start of play rule):
		repeat with item running through things:
			if description of the item is "":
				say "[item] has no description."
	
	Section 2 - Story
	
	The Staff Break Room is a room.
	
	The player carries an orange, a Bic pen, and a napkin. The description of the orange is "It's a small hard pinch-skinned thing from the lunch room, probably with lots of pips and no juice."
	
	The description of the napkin is "Slightly crumpled."


Example: *** Big Sky Country
Location: When play ends
RecipeLocation: Ending The Story
Index: Resuming play after an accidental death
Description: Allowing the player to continue play after a fatal accident, but penalising them by scattering their possessions around the game map.
For: Z-Machine

^^{when play ends+rb+} ^^{rules: run at end of story}
^^{end of story: bringing the player back from death}
^^{death: bringing the player back from death}
^^{losing the story: bringing the player back from death}

Some older games allowed the player to be resurrected after a death, but punished them by distributing his possessions far and wide. Here we emulate that effect.

	{*}"Big Sky Country"
	
	Use scoring.
	
	When play begins: say "There's a bit of a drive over from Anaconda, Montana, and then through a couple or three ghost towns, but finally you find what you're looking for, and strike out on foot..."
	
	Entrance to Devil's Canyon is a room. "You are at the top of a steep road, which proceeds down into the canyon proper." A sign is in Devil's Canyon. It is fixed in place. "An ominous sign has been put up by the local sheriff's office." The description is "PROCEED AT OWN RISK - NO RESCUES!"
	
	Instead of going down when a random chance of 1 in 3 succeeds:
		say "Whoooops, your footing is not as secure as you thought...";
		end the story.
	
	Dusty Path is below Entrance. "A dusty path, with grey-brown thorny bushes on either side. Immediately to your right is a sheer drop; far below you can see the rusting remains of a Model T that some fool tried to drive by here."
	
	Hairpin is below Dusty Path. "A sharp bend in the road, doubling back down towards the bottom of the canyon. Just north of here there is also a small cavern of some kind[if the stick pin is in the cavern], which attracts your eye with some glittery thing[end if]."
	
	The Cavern is north of Hairpin. "Really not much more than a little hollow in the side of the canyon." In the cavern are a snake and a diamond stick pin. The snake is an animal. The description of the snake is "You're no expert, but it looks like a rattler."
	
	Instead of taking the diamond stick pin in the presence of the snake: say "Turns out the snake is partial to that there pin, and takes exception to your intending to make off with it."; end the story.

In a fuller implementation of this game, we might make it possible to get by the snake, but in this version, it's just going to remain troublesome.

	{**}Crooked Path is below Hairpin. "You're about two thirds of the way down to the bottom of the cavern at this point."
	
	At the Spot is below Crooked Path. "This'll be it: a bare patch of ground that might as well have an X painted right on it."
	
	Rule for supplying a missing noun while digging:
		now noun is the location.
	
	Understand "dig" or "dig hole/here" or "dig in ground/dirt/earth" as digging. Digging is an action applying to one thing.
	
	Instead of digging at the spot:
		say "You dig and dig, and after a half hour or so, sure enough, you do turn up a big box of gold! You're going to be richer than God and Bill Gates put together.";
		increase the score by 5;
		end the story finally.
	
	Instead of digging at the spot when the player does not carry the shovel:
		say "What, without your shovel? That won't work too well."
	
	The player carries a walking stick. The player wears a hat, a whistle, and a daypack. The daypack contains a mylar blanket, a granola bar, a cellular phone, a water bottle, a folding shovel, and a photocopied map. The granola bar is edible. Instead of drinking the water, say "You quench your thirst, for the time being." The description of the map is "The map shows the winding path of Devil's Canyon, with a large X down by the south end. That would be where your uncle Jesse buried the gold from the train robbery."
	
	The maximum score is 5.
	
	When play ends when the story has not ended finally:
		say "Oh dear, that ought to be fatal! However, if you like I can get you out of it...
	
		Shall I? >";
		if the player consents:
			repeat with item running through things had by the player:
				move the item to a random visited room;
			say "A strong wind picks you up and sets you back at [the location], though perhaps minus a few of your things.";
			resume the story;
			try looking.

`If the player consents` is just a convenient way to ask a yes/no question that the player must answer before going on with the game.


Example: * Bikini Atoll
Location: Printing the banner text
RecipeLocation: Start-Up Features
Index: Banner printing at appropriate times
Description: Delaying the banner for later.
For: Z-Machine

^^{banner text} ^^{when play begins+rb+: printing the banner text+activity+}
^^{initial state of the world: delaying the banner text}

	{*}"Bikini Atoll" by Edward Teller
	
	The Hut and the Tropical Beach are rooms.
	
	The conch shell is in the Hut. After taking the shell for the first time: say "As you gather the oddly-warm conch shell into your arms, you experience a sudden flash of deja-vu...[banner text]"; move the player to the Tropical Beach.
	
	Rule for printing the banner text when the player is not carrying the shell: do nothing.
	
	Test me with "look / examine shell / get shell / look".

(By tradition, and as a courtesy to all the people who have worked on Inform, authors ensure that the banner is printed some time near the beginning of each game played. So please only defer it, rather than suppress it altogether.)


Example: * Blackout
Location: Replacements
RecipeLocation: Varying What Is Written
Index: Filtering text output in room names
Description: Filtering the names of rooms printed while in darkness.
For: Z-Machine

^^{text: replacing parts of a text}
^^{characters (letters): replacing in text} ^^{regular expressions} ^^{text: regular expressions}
^^{darkness: printing the name of a dark room+activity+} ^^{names: printing the name of a dark room+activity+} ^^{rooms+kind+: name of a dark room}

In this example, we want the names of rooms to be asterisked out if the player wanders around without the benefit of a candle. We can do this by treating the room names as text, then replacing every letter:

	{*}"Blackout"
	
	Tiny Room is a dark room. Absurdly Long-Named Room is a dark room. It is west of Tiny Room.
	
	The Candle Factory is north of Tiny Room. It contains a beeswax candle. The beeswax candle is lit.
	
	Rule for printing the name of a dark room:
		let N be "[location]";
		replace the regular expression "\w" in N with "*";
		say "[N]".
	
	Test me with "w / look / e / n / get candle / s / w".

Notice that the hyphen in the Absurdly Long-Named Room does not get replaced. We could replace even that, if we liked, with

		replace the regular expression "\S" in N with "*";

which would catch every character that is not a space.


Example: * Blankness
Location: Starting the virtual machine
RecipeLocation: The Status Line
Index: Blanking the status line before play
Description: Emptying the status line during the first screen of the game.
For: Z-Machine

^^{status line}
^^{left hand status line (- text)+glob+} ^^{right hand status line (- text)+glob+}
^^{virtual machine: starting the virtual machine+activity+}

Occasionally we want to print something as our first screen and then pause the game. By default, Inform will print a rather odd status line, with ``You`` on the left side and ``0`` on the right. This is because the left hand status line is set to display the location, but (because we're not done with the when-play-begins rules) the player has not yet even been moved to a room.

We can tidy this up in the `starting the virtual machine` activity, by temporarily changing the status line content. We will not provide game-pausing code here, because that is easily done by extension; so:

	{*}"Blankness"
	
	When play begins:
		say "take me home";
		wait for any key;
		say " yeah";
		wait for any key;
		say " yeah";
		pause the game;
		now the left hand status line is "[location]";
		now the right hand status line is "[turn count]".
	
	Before starting the virtual machine:
		now the left hand status line is "";
		now the right hand status line is "".
	
	Paradise City is a room. The description of Paradise City is "The grass is green and the girls are pretty."

Quite a modest effect, but occasionally useful.


Example: * Blink
Location: Defining segmented text substitutions with I6
RecipeLocation: Varying What Is Written
Index: Creating our own text variations rules
Description: Making a `by atmosphere` token, allowing us to design our own text variations such as `"[one of]normal[or]gloomy[or]scary[by atmosphere]"`.
For: Z-Machine

^^{I6: inclusions: phrase elements}
^^{text substitutions: defining: segmented} ^^{defining: text substitutions: segmented}

Suppose we are writing a game in which the mood of the piece changes, and we would like to have lots of descriptions that vary according to its current state. We might in that case want to create our own `"[by atmosphere]"` token, to control text variations, like this:

	{*}"Blink"
	
	Atmosphere is a kind of value. The atmospheres are normal, melancholy, and creepy.
	
	The current atmosphere is an atmosphere that varies.
	The current atmosphere variable is defined by Inter as "current_atmosphere".
	
	To say by atmosphere -- ending say_one_of with marker I7_SOO_ATM:
		(- {-close-brace} -).

Since we're operating within the untyped Inform 6, we can make use of the fact that kinds of value are (internally) just constants, enumerated in the same order in which they were originally defined. In other words, `normal` at the I6 level translates to 1, `melancholy` to 2, and `creepy` to 3; so we can return the value of the current atmosphere, and thereby select option 1, 2, or 3:

	{**}Include (-
	Global current_atmosphere = 1;
	[ I7_SOO_ATM oldval count;
		if (count < current_atmosphere) return count;
		return current_atmosphere; ];
	-)

And that concludes the hard part. Now to test that it works:

	{**}The Flat is a room. "A small [one of]but cozy[or]depressing[or]imprisoning[by atmosphere] flat. Outside the window, the sun is [one of][or][or]apparently [by atmosphere]shining and there is a brisk breeze through the leaves of the birch trees. [one of]It would be quite nice weather for a walk[or]The rest of the world apparently has no appreciation of what you suffer[or]It all looks deceptively normal[by atmosphere]."
	
	Instead of waiting when the current atmosphere is normal:
		say "Everything stretches wide and flat for just a moment, as though all the world around you were painted on a thin rubber sheet that is being [italic type]stretched[roman type]. Then it snaps back into place, leaving your ears ringing. But that little glitch was enough to warn you. Someone is tampering with space-time again. Someone very close by.";
		now the current atmosphere is creepy.
	
	Test me with "look / z / look".


Example: *** Bogart
Location: Defining new prepositions
RecipeLocation: Clothing
Index: Clothing that layers
Description: Clothing for the player that layers, so that items cannot be taken off in the wrong order, and the player's inventory lists only the clothing that is currently visible.
For: Z-Machine

^^{clothing: layering and regions of the body}
^^{relations: for clothing}

We have two things to keep track of with our layering clothing: what currently is covering something else; and what *can* cover something else. This implementation goes for a fairly simple treatment, assuming that each item of clothing will completely conceal those beneath it, and that we are not implementing entire sets of shirts, jackets, etc. But it will do for a demonstration.

	{*}"Bogart"
	
	Section 1 - Clothing Behavior

First we make our relation to represent what *is* underneath another item:

	{**}Underlying relates one thing to various things. The verb to underlie means the underlying relation. The verb to be under implies the underlying relation.

And now we prevent taking a lower layer off before the thing that is worn over it:

	{**}Before taking off something which underlies something (called the impediment) which is worn by the player:
	  say "(first removing [the impediment])[command clarification break]";
	  silently try taking off the impediment;
	if the noun underlies something which is worn by the player, stop the action.
	
	Check taking off:
		if the noun underlies something (called the impediment) which is worn by the player, say "[The impediment] [are] in the way." instead.
	
	Carry out taking off:
		now the noun is not underlaid by anything.
	
	Report taking off something:
		say "[We] [are] now wearing [a list of uppermost things worn by the player]." instead.
	
	Definition: a thing is uppermost if it is not under something.

That covers order of clothing removal, but we also want to restrict what can be worn on top of what else. This time we need Inform to have some idea of what customarily can be layered on top of what other clothing:

	{**}Overlying relates one thing to various things. The verb to overlie means the overlying relation.
	
	Covering relates a thing (called A) to a thing (called B) when the number of steps via the overlying relation from A to B is greater than 0. The verb to cover means the covering relation.

With these definitions, we can say that a jacket should go over a shirt and a shirt over an undershirt (say), and then Inform will know that a jacket will cover both shirt and undershirt.

	{**}Before wearing something when something (called the impediment) which covers the noun is worn by the player:
		while the player wears something which covers the noun:
			say "(first removing [the impediment])[command clarification break]";
			silently try taking off the impediment;
			if the player is wearing the impediment, stop the action.
	
	Carry out wearing:
		if the noun covers something (called the hidden item) worn by the player, now the hidden item underlies the noun.
	
	Instead of looking under something which is worn by the player:
		if something (called the underwear) underlies the noun, say "[We] [peek] at [the underwear]. Yup, still there.";
		otherwise say "Just [us] in there."
	
	Instead of taking inventory:
		say "[if the player carries something][We]['re] carrying [a list of things carried by the player][else][We]['re] empty-handed[end if][if the player wears something]. [We] [are] wearing [a list of uppermost things worn by the player][end if]."
	
	To peek is a verb.

Notice that our inventory only describes the things that the player can see as the upper layer of clothing.

	{**}Section 2 - The Scenario
	
	The Trailer is a room. "A full-length mirror is the main amenity in here, and that suits you just fine."  The full-length mirror is scenery in the Trailer. Instead of examining or searching the mirror, try taking inventory.
	
	The player wears a fedora, a jacket, a shirt, some undershorts, an undershirt, some slacks, a pair of socks, and a pair of shoes.
	
	The shirt underlies the jacket. The pair of socks underlies the pair of shoes. The undershorts underlie the slacks. The undershirt underlies the shirt.
	
	The jacket overlies the shirt. The shoes overlie the socks. The slacks overlie the undershorts. The shirt overlies the undershirt.
	
	Test me with "x mirror / remove fedora / remove jacket / remove shirt / remove slacks / remove undershirt / remove shoes / remove socks / remove shorts / remove undershorts".

If we further wanted to prevent the player from taking off clothes in inappropriate places, we might add something like this:

	Instead of taking off something in the presence of someone who is not the player:
		say "[We] [are] far too modest to strip in public."


Example: * Bosch
Location: Stored actions
RecipeLocation: Scoring
Index: FULL SCORE using a list of stored actions
Description: Creating a list of actions that will earn the player points, and using this both to change the score and to give ``FULL SCORE`` reports.
For: Z-Machine

^^{scoring: >FULL SCORE: using a list of stored actions}

We could, if we wanted, make a table of stored actions all of which represent things that will earn points for the player. For instance:

	{*}"Bosch"
	
	Use scoring.
	
	The Garden of Excess is a room. The gilded lily is an edible thing in the Garden of Excess.
	
	The Pathway to Desire is west of the Garden of Excess. The emerald leaf is in the Pathway.
	
	Table of Valuable Actions
	relevant action	point value	turn stamp
	taking the emerald leaf	15	-1
	eating the gilded lily	5	-1

(And our list would presumably continue from there, in the full game.)

	{**}The maximum score is 25.
	
	After doing something:
		repeat through Table of Valuable Actions:
			if the current action is the relevant action entry and turn stamp entry is less than 0:
				now the turn stamp entry is the turn count;
				increase the score by the point value entry;
		continue the action.
	
	Understand "full score" or "full" as requesting the complete score. Requesting the complete score is an action out of world.
	
	Check requesting the complete score:
		if the score is 0, say "You have not yet achieved anything of note." instead.
	
	Carry out requesting the complete score:
		say "So far you have received points for the following: [line break]";
		sort the Table of Valuable Actions in turn stamp order;
		repeat through the Table of Valuable Actions:
			if the turn stamp entry is greater than 0:
				say "[line break]  [relevant action entry]: [point value entry] points";
		say line break.
	
	Test me with "eat lily / w / full score / get leaf / full".

This system is tidy, but limited: we cannot give actions interesting names in the score list, like `seducing the pirate's daughter` or `collecting a valuable artifact`. So it will not be ideal in all situations, but it has the virtue of being easy to extend, and of listing all of the player's successes in the order in which they occurred in their play-through.


Example: **** Boston Cream
Location: Spontaneous actions by other people
RecipeLocation: Goal-Seeking Characters
Index: Person who pursues their own goals each turn
Description: A fuller implementation of Ogg, giving him a motivation of his own and allowing him to react to the situation created by the player.
For: Z-Machine

^^{characters (people): acting spontaneously} ^^{actions: spontaneous by other people}

	{*}"Boston Cream"
	
	Use scoring.
	
	The Donut Shop is a room. "Vibrantly decorated in donut colors: pink, brown, and cream."
	
	Ogg is a man in the Donut Shop. "Ogg is slumped in the corner[if Ogg carries something] with [a list of things carried by Ogg][end if]. He wears a nametag which says 'HELLO MY NAME IS OG.'" Understand "og" as Ogg. Ogg wears a nametag. The description of the nametag is "Very neatly written."
	
	The Donut Shop contains a transparent closed openable locked lockable enterable container called a case. The case is fixed in place. The case contains some cake donuts, some jelly donuts, and some apple fritters. "The [if unopenable]damaged[otherwise]gleaming[end if] donut case [if something is in the case]contains [a list of things in the case][otherwise]has been stripped of its contents[end if]." The cake donuts, the jelly donuts, and the apple fritters are edible.
	
	The matching key of the case is a silver key. The silver key is in a mesh basket. The mesh basket is closed, transparent, and openable. It is in the Donut Shop.
	
	Before someone taking something which is carried by the player:
		if the person asked cannot touch the player:
			say "Ogg looks with a fixed frown at [the noun].";
			continue the action;
		say "[The person asked] comes up and shakes your arm until you drop [the noun].";
		say line break;
		silently try dropping the noun;
		stop the action.
	
	Before someone unlocking a locked thing with something which is not carried by the person asked:
		try the person asked taking the second noun;
		stop the action.
	
	Before someone opening a locked thing (called the sealed chest):
		if the person asked can see the matching key of the sealed chest:
			if the matching key of the sealed chest is enclosed by the sealed chest:
				say "Seeing the paradoxical location of [the matching key of the sealed chest], [the person asked] gives a howl of rage.";
				increment the score;
				end the story finally saying "You have thwarted Ogg";
			otherwise:
				try the person asked unlocking the sealed chest with the matching key of the sealed chest;
			stop the action.
	
	Before someone taking something which is in a closed container (called the shut chest):
		try the person asked opening the shut chest;
		stop the action.
	
	Ogg has a number called hunger. The hunger of Ogg is 0.
	
	Every turn:
		increment the hunger of Ogg;
		if the hunger of Ogg is 2 and Ogg is visible, say "Ogg's stomach growls.";
		if the hunger of Ogg is 3 and Ogg is visible:
			if Ogg can see an edible thing (called the target):
				say "Ogg eyes [the target] with obvious intent.";
			otherwise:
				say "Ogg glances at you in a disturbingly shifty way.";
		if the hunger of Ogg is greater than 3:
			if Ogg carries an edible thing (called the target):
				try Ogg eating the target;
			otherwise:
				let new target be a random edible thing which can be seen by Ogg;
				if the new target is a thing:
					try Ogg taking the new target;
				otherwise:
					if Ogg can touch the player, end the story saying "Ogg is gnawing your ankle";
					otherwise try Ogg taking the player.
	
	The crumbs are a thing. "Crumbs of [the list of edible things which cannot be seen by the player] lie scattered over the whole floor."
	
	Instead of asking Ogg to try doing something when Ogg cannot touch the player:
		say "Ogg tilts his head and shrugs, unable to hear your instruction clearly."
	
	Instead of asking Ogg to try eating something:
		say "It's not as though Ogg really needs any encouragement in that department, is it?"
	
	Definition: Ogg is hungry if the hunger of Ogg is greater than 2.
	
	Persuasion rule for asking Ogg to try doing something: if Ogg is hungry, persuasion fails; persuasion succeeds.
	
	Persuasion rule for asking Ogg to try giving something edible to the player:
		persuasion fails.
	
	Unsuccessful attempt by Ogg doing something:
		if the reason the action failed is a failing listed in the Table of Ogg Retorts:
			say "[reply entry][paragraph break]";
		otherwise:
			say "Ogg looks adorably confused."
	
	Table of Ogg Retorts
	failing	reply
	can't take people's possessions rule	"'Ogg too polite.'"
	can't take other people rule	"'Ogg not that greedy.'"
	can't take scenery rule	"'[The noun] very very heavy.'"
	can't take what's fixed in place rule	"'[The noun] very heavy."
	can't drop what's not held rule	"'Hunh?'"
	
	Carry out Ogg eating an edible thing:
		move the crumbs to the holder of Ogg;
		now the hunger of Ogg is 0.
	
	Report Ogg unlocking something with something:
		say "Ogg struggles a bit with [the second noun] in the lock of [the noun], but does eventually succeed. 'Hunh!' says Ogg.";
		stop the action.
	
	Carry out Ogg opening the case when the case has been open:
		now the case is unopenable.
	
	Instead of closing the unopenable case:
		say "The glass panels are no longer properly seated in their tracks, and the case cannot be closed ever again."
	
	Report Ogg opening the unopenable case:
		say "Ogg forces [the case] so hard that it does break.";
		stop the action.
	
	Report Ogg opening the case:
		say "Ogg yanks [the noun] open with such force that you fear for its structural integrity.";
		stop the action.
	
	Report Ogg taking something edible:
		say "Ogg acquires [the noun] with a look of tender affection.";
		stop the action.
	
	Report Ogg eating something:
		say "Ogg chows down on [the noun], scattering crumbs in all directions.";
		stop the action.
	
	Report Ogg eating something when the number of visible edible things is 1:
		say "Ogg eats [the noun] in his trademark style. You can no longer bear to watch.";
		stop the action.
	
	After entering the case:
		say "You climb inside the case, folding yourself up uncomfortably."
	
	After locking the case with something when the player is in the case:
		say "You turn the key firmly in the lock -- amazing it locks from within, but it does -- and settle yourself for a long wait, hoping this thing is not air-tight."
	
	The maximum score is 1.
	
	Test me with "open mesh / get key / unlock case / open case / enter case / close case / lock case / wait / wait".


Example: *** Bowler Hats and Baby Geese
Location: During scenes
RecipeLocation: Scripted Scenes
Index: Scenes which restrict movement
Description: Creating a category of scenes that restrict the player's behaviour.
For: Z-Machine

^^{Scenes which restrict movement}

Scenes can have properties – a fact that is very useful when it comes to writing a series of scenes that all need to act alike in some respect.

Suppose we have a plot that features a number of scripted scenes, where we need the player to stand still and wait while the events of the scene play out. One way to set this up is to create a property for such scenes – let's call them `restricted` – and then write a rule that keeps the player in place while the scene happens:

	{*}"Bowler Hats and Baby Geese"
	
	Section 1 - The Procedure
	
	A scene can be restricted or free.
	
	Instead of going somewhere during a restricted scene:
		say "Better to stay here for the moment and find out what is going to happen next."

And now let's set up our restricted scene. In it, a clown is going to turn up wherever the player is (it doesn't matter where on the map they've gotten to at this point) and do a performance; the player will not be able to leave the area until the performance completes. We'll start with the setting:

	{**}Section 2 - The Stage and Props
	
	The Broad Lawn is a room. "A sort of fun fair has been set up on this broad lawn, with the House as a backdrop: it's an attempt to give local children something to do during the bank holiday. In typical fashion, everyone is doing a very good job of ignoring the House itself, despite its swarthy roofline and dozens of blacked-out windows."
	
	The House is scenery in the Broad Lawn. The description is "A cautious vagueness about the nature of the inhabitants is generally considered a good idea. They might be gods, or minor demons, or they might be aliens from space, or possibly they are embodiments of physical principles, or expressions of universal human experience, or... at any rate they can run time backward and forward so it warbles like an old cassette. And they're always about when somebody dies. Other than that, they're very good neighbors and no one has a word to say against."
	
	Instead of entering the House:
		say "You can't go in, of course. It's not a house for people."
	
	The Gazebo is north of the Broad Lawn. "The gazebo is sometimes used for bands, but at the moment has been appropriated for the distribution of lemonade."
	
	The clown is a man. "A clown wearing [a list of things worn by the clown] stands nearby." The description is "He winks back at you."
	
	The clown wears a purple polka-dot bowler hat. He carries a supply of baby geese. The description of the supply of baby geese is "Three or four. Or five. It's hard to count." Understand "goose" or "gosling" or "goslings" as the supply of baby geese.
	
	There are some eggs. The description of the eggs is "A blur, really."
	
	There is a Spanish omelet. The description of the Spanish omelet is "Exquisitely prepared."

...And now the scene itself:

	{**}Section 3 - The Scenes
	
	The Clown Performance is a restricted scene. Clown Performance begins when the turn count is 3.
	
	When Clown Performance begins:
		move the clown to the location.
	
	Every turn during Clown Performance:
		repeat through the Table of Clowning:
			say "[event description entry][paragraph break]";
			blank out the whole row;
			stop.
	
	When Clown Performance ends:
		now the eggs are nowhere;
		now the clown carries the omelet.
	
	Clown Performance ends when the number of filled rows in the Table of Clowning is 0.
	
	Table of Clowning
	event description
	"A clown with a purple polka-dot bowler hat strides into the vicinity and begins to juggle baby geese."
	"While the clown juggles, the baby geese visibly grow older and larger. The clown becomes unnerved."
	"In an attempt to resolve the problem, the clown reverses the direction of his juggling. The geese revert to goslings."
	"The goslings become smaller and smaller until the clown is juggling goose eggs[replace eggs]."
	"The clown throws all the eggs into the air at once and catches them in the bowler hat. He takes a bow; the audience applauds. As a final gesture, he upends his hat to release a perfectly cooked omelet."
	
	To say replace eggs:
		now the supply of baby geese is nowhere;
		now the clown carries the eggs.
	
	Free Time is a scene. Free Time begins when Clown Performance Ends.
	
	Test me with "scenes / n / z/ z / look / x geese / s / x geese / x eggs / z / s".


Example: ** Bribery
Location: New rules
RecipeLocation: Barter and Exchange
Index: GIVE command extended
Description: A ``GIVE`` command that gets rid of Inform's default refusal message in favor of something a bit more sophisticated.
For: Z-Machine

^^{giving it to+action+}

If we want to rewrite the functionality of a command that usually ends with a `block...` rule, we will have to begin by turning the blocking off.

	{*}"Bribery"
	
	The block giving rule is not listed in the check giving it to rules.

As it happens, correct behaviour is built into the ``GIVE`` command once the `block giving rule` is turned off, so we do not have to write a replacement report or carry-out rule; the object will be transferred to the possession of the caterpillar. But we do want to adjust the action just a little so that our gift cheers up the recipient:

	{**}Carry out giving (this is the gratitude for gifts rule): improve the mood of the second noun.
	
	Mood is a kind of value. The moods are hostile, suspicious, indifferent, friendly, and adoring. An animal has a mood. An animal is usually indifferent.
	
	To improve the mood of (character - an animal):
		if the mood of character is less than friendly, now the mood of the character is the mood after the mood of the character.

Now whenever we give something to an animal, the animal will be pleased about the present. Of course, we might also want to add a check rule to giving, to see whether the offering is something the recipient really wants:

	{**}Check giving (this is the polite refusal of unwanted objects rule):
		unless the noun interests the second noun:
			say "[The second noun] disdainfully refuses [the noun]." instead.
	
	To decide whether (item - a thing) interests (character - a person):
		if the character has the item, no;
		if the item is edible, yes;
		no.
	
	Instead of showing something to someone:
	try giving the noun to the second noun.

There is already a perfectly workable report rule that will describe what happens when we give something to someone, but let's say we want to report on the recipient's changed mood, too:

	{**}After giving something to someone:
		say "You give [the noun] to [the second noun], who appears mollified and is now merely [mood of the second noun]."

And the rest is all scenario:

	{**}The Leafy Branch is a room. "You stand on smooth bark dappled by sunlight. The scent-trail runs forward to home.
	
	The branch continues forward and backward from here, and a stem extends forward-up."
	
	Instead of going south in Leafy Branch, say "You must not back down! The scent trail leads onward!"
	
	The Very Hungry Caterpillar is a hostile animal in the Leafy Branch. "[The Caterpillar] looks [mood]." Instead of examining the Caterpillar, say "[The caterpillar] appears [mood]."
	
	The player carries an edible thing called a peanut crumb. The carrying capacity of the player is 1. After taking something, say "You lift [the noun], though it is nearly your own size."
	
	Instead of going north in the presence of a hostile caterpillar:
		say "[The Caterpillar] moves to block your exit, glaring down at you with all the bristles on its skin extended to full size."
	
	Instead of going north in the presence of a suspicious caterpillar:
		say "[The Caterpillar] moves to block your exit, though it might allow you past if you offered further tribute."
	
	The Leaf Face is above the branch. "The smooth and shiny surface of the leaf extends forward from here, but you have lost the scent-trail. This is not the way home."  The pear fragment is an edible thing in Leaf Face. The dead aphid is a thing in Leaf Face.
	
	The Twig is north of Leafy Branch. "The scent-trail is weak but not entirely gone, and you pursue it faithfully..."
	
	After going to the Twig:
		say "The scent-trail is weak but not entirely gone, and you pursue it faithfully...";
		end the story finally.
	
	Understand "forward-up" as up. Understand "forward" as north. Understand "backward" as south.  Understand "backward-down" as down.
	
	Test me with "forward / give crumb to caterpillar / forward / forward-up / get aphid / get fragment / down / give aphid to caterpillar / drop aphid / forward-up / get fragment / down / give fragment / forward".


Example: *** Brown
Location: Parts of things
RecipeLocation: Painting and Labelling Devices
Index: Red sticky label
Description: A red sticky label which can be attached to anything in the game, or removed again.
For: Z-Machine

^^{Red sticky label}

	{*}"Brown"
	
	The Shipping Room is a room. The red sticky label is a thing carried by the player. The description of the red sticky label is "It reads: AIRMAIL[if the label is part of something (called the parent)]. It is stuck to [the parent][end if]."
	
	A black crate is in Shipping. The description is "A boring black crate."  The brown crate is a thing in Shipping. The description is "An ordinary brown crate."
	
	After examining something when the label is part of the noun:
		say "A bright red sticky label is attached to [the noun]!"

Here is the essential point: whenever we ``ATTACH LABEL TO`` something, it becomes part of that object.

	{**}Instead of tying the red sticky label to something:
		now the red sticky label is part of the second noun;
		say "You stick [the label] to [the second noun]."

And of course the label cannot be stuck to itself or to more than one thing at a time.

	{**}Before tying the label to something when the label is part of something:
		if the label is part of the second noun:
			say "[The label] is already stuck to [the second noun]." instead;
		otherwise:
			say "(first freeing the label)[line break]";
			silently try taking the label;
			if the label is part of something, stop the action.
	
	Instead of tying the red sticky label to the label:
		say "That would ruin the label entirely."
	
	Instead of taking the label when the label is part of something:
		now the player carries the label;
		say "You peel the label off again."

Much of the rest is just tidying to make sure that the player's commands are redirected into the right syntax.

	{**}Instead of tying something to the label:
		try tying the label to the noun.
	
	Instead of putting the label on something:
		try tying the label to the second noun.
	
	Instead of inserting the label into something:
		try tying the label to the second noun.
	
	Understand the commands "stick" or "apply" as "tie".

We could have created a new `sticking` action, but to keep the example short we will use the built-in `tying it to` action instead, and respond to the command ``STICK`` just as if it were ``TIE``.

	{**}Understand "peel [something]" or "peel off [something]" as taking.
	
	Test me with "i / put label on the black crate / look / x black / x label / get the label / apply label to brown crate / look / x brown / peel off label / stick label to label".


Example: ** Bruneseau's Journey
Location: The past and perfect tenses
RecipeLocation: Fire
Index: Lighting and relighting a candle
Description: A candle which reacts to lighting and blowing actions differently depending on whether it has already been lit once.
For: Z-Machine

^^{Lighting and relighting a candle}

> "Sire," said the Minister of the Interior to Napoleon, "yesterday I saw the most intrepid man in your Empire." - "What man is that?" said the Emperor brusquely, "and what has he done?" - "He wants to do something, Sire." - "What is it?" - "To visit the sewers of Paris."
> 	
> This man existed and his name was Bruneseau.
> 	
> - Victor Hugo, Les Miserables

Let's say that our intrepid explorer has a candle that can be lit and blown out again, and should accordingly appear unlit, burning, or partly burnt:

	{*}"Bruneseau's Journey"
	
	The Sewer Beneath St Denis is a room. "A narrow, stone-lined passageway, with only a little ledge to walk above the level of the refuse that flows down towards the Seine."
	
	The candle is carried by the player. The description of the candle is "A candle, [if the candle has been lit]partially burnt[otherwise]still in pristine condition with untouched wick[end if]."
	
	Instead of examining the lit candle, say "It burns with a pure heart."
	
	The block burning rule is not listed in the check burning rules.
	
	Instead of burning the lit candle:
		say "The candle is already lit."
	
	Check burning:
		if the noun is not the candle, say "[The noun] cannot profitably be set on fire."
	
	Carry out burning the candle:
		now the candle is lit.
	
	Report burning:
		if the candle had been lit, say "You relight the candle.";
		otherwise say "You light the candle for the first time.".
	
	Understand "blow out [something]" as blowing out. Understand "blow [something] out" as blowing out. Blowing out is an action applying to one thing.
	
	Carry out blowing out the candle:
		now the candle is unlit.
	
	Report blowing out:
		if the noun is the candle and the candle was lit, say "You blow out [the noun].";
		otherwise say "You blow on [the noun], to little effect."
	
	Test me with "x candle / light candle / x candle / blow out candle / x candle".

We must be careful: `if the noun was lit` would throw errors because past-tense rules can only be applied to specific items, not to variables that could be anything.



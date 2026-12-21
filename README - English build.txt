RimTalk - Expand Memory (English build - 1.7 Fix)
=================================================
Original mod by SANGUO (Steam Workshop id 3608181242).
English build by concrete.
RimWorld 1.7 update and fixes by MoshB.

This is the same mod with all of its text in English, updated and verified for RimWorld 1.7.
Use it INSTEAD of the original: both carry the same mod id, so the game loads only one of them.

Needs: Harmony, RimTalk. Load order: Harmony ... RimTalk, this mod. For RimWorld 1.7.


1.7 Fix Notes (MoshB):
- Verified RimWorld 1.7 compatibility.
- Cleaned up optional chat debug logging (toggleable, off by default):
  * Correctly marks player announcements as "To=Everyone".
  * Properly unpacks and displays pawn chat replies.
  * Separated from RimTalk-ExpandActions bridge logs to prevent duplicates.


1. WHAT WAS CHINESE, AND WHAT IS ENGLISH NOW
--------------------------------------------
The mod already had English for its menus, but a lot of text was written straight into its program file in
Chinese, where no language file can reach it. That is what showed in the memory window:
- when something happened        "a few hours ago", "yesterday" ...
- what a colonist did            "In a row, 3 times: hauling steel.", "Shot at <name>"
- recorded talks                 "[Participants: <names>]"
- the day summaries              the AI was ASKED IN CHINESE to write them, so it answered in Chinese.
                                   The two instructions are English now and ask for plain English.
- the edit window of a memory, its tags, the "sum up / archive" questions and messages, the knowledge
    library's categories, the tag tester, and every line the mod writes to the game log.
All of it also went to the AI with every reply, mixed into English text. That is over too.
Also: 49 labels in the English language file reworded (plain names for the four layers, clearer buttons,
a real how-to behind the "How to use" button), the Memory button's tooltip, and the mod description.


2. THE MEMORY WINDOW  (button "Memory" at the bottom of the screen)
-------------------------------------------------------------------
WHAT IT IS
Every colonist keeps memories. Each time one of them speaks, RimTalk's AI is given a handful of that
colonist's memories - by default up to 10: the 3 freshest talks word for word, and 7 more picked by how
important and how recent they are. That is why they can bring up yesterday's fight or last week's wedding.
In the window you read, fix, pin or remove what each of them remembers.

THE FOUR LAYERS, NEWEST TO OLDEST          (the short names in brackets are the mod's own)
  Fresh (ABM, blue)             The last day, word for word: the talks they were in and what they did.
                                Gone after 24 hours (talks move on to Recent, deeds are dropped).
  Recent (SCM, green)           Talks of the last few days that wait to be summed up. They fade by
                                themselves in about three days. At most 20 per colonist.
  Day summaries (ELS, yellow)   Once a day, at midnight, the AI sums up each colonist's day in a few
                                lines. They fade over about 40 days. At most 50.
  Long-term (CLPA, purple)      Every 15 days the AI boils the day summaries down into one lasting
                                note. These fade over about two game years (120 days). At most 50.
All of this runs by itself. You never have to press anything.

READING A CARD
  Top line        layer, kind (Conversation, Action or Summarization) and when it happened
  Two thin bars   importance on the left, freshness on the right (hover for the numbers)
  The text        hover over it to read all of it
  Pencil          edit the text, the tags and your own notes
  Arrow           pin. A pinned memory is never forgotten and is given to the AI more often.

PICKING CARDS
  Click = one.  Ctrl+click = add or remove one.  Shift+click = everything in between.  Drag = a box.
  With nothing picked, the buttons on the left work on everything that is shown.

THE BUTTONS ON THE LEFT
  Layers / Type               choose what is shown
  Sum up N fresh, M recent    the AI turns them into a day summary, now
  Archive                     the AI turns the day summaries you picked into one long-term note, now
  Delete                      gone for good
  Sum up all colonists now    the midnight job, right away, for everyone
  Export / Import             save one colonist's memories to a file, or load them back
  Right-click a layer name    write a memory yourself. A good way to give someone a past:
                              "Grew up in the slums of a glitterworld. Does not trust doctors."

THE BUTTONS AT THE TOP
  How to use        this explanation, inside the game
  Knowledge         facts everyone should know (see 3 below)
  Summary Prompt    the instructions the AI follows when it writes summaries (see 4 below)
  Preview           shows exactly which memories and knowledge the AI would be given right now
  Everyone on the map    also shows prisoners, slaves and guests in the list of names

THINGS YOU CAN DO WITH IT
- Someone keeps bringing up something stale: delete that memory, or unpin it.
- Someone should never forget something: pin it (a wedding, a death, a promise, a grudge).
- Plant a secret or a lie: write a memory into one colonist only. Nobody else knows it.
- Fix nonsense in a summary: pencil, correct it, save. An edited memory counts a little more.
- Start over with one colonist: show all layers, pick nothing, "Delete ALL shown".


3. KNOWLEDGE  (facts that are not anyone's memory)
--------------------------------------------------
Button "Knowledge" in the memory window. An entry is: one or more TAGS, an importance, a text, and whether
everyone knows it or one colonist only. Up to 5 entries are given to the AI per reply.

An entry is used when one of its tags appears in what is being talked about, or in the description of who
is talking. That description holds, in plain words: the name, "baby infant" / "child kid" / "teenager" /
"adult", the sex, the race and xenotype, "colonist" / "prisoner" / "slave" / "guest visitor", traits, every
skill of 5 or more with its level ("shooting12"), "shooting adept" from 10 and "shooting expert" from 15,
"injured" or "healthy", up to five relatives' names and the two backstory titles. So:
      tag  prisoner          ->  used whenever a prisoner speaks or is spoken to
      tag  cooking expert    ->  only for your best cooks
      tag  <a colonist's name>  ->  whenever that colonist is in the talk
Match mode "Any" = one tag is enough; "All" = every tag must be there. Tags are found as parts of words too
("war" is in "warm"), so use tags of four letters or more.
Examples:
      rules,colony      We never eat human meat here. Whoever does is cast out.
      lore,planet       The old road to the north leads to the ruins of a mechanoid hive.
      prisoner          Prisoners here are fed twice a day and are never beaten.
"Auto Generate" (both off unless you tick them): "colonist status" writes one entry per colonist that says
how long they have been in the colony and what they are - that works in English. "Event record" tries to
pick big events out of the game's log; it was built for Chinese sentences and catches little in English,
apart from raids.


4. THE SUMMARIES
----------------
Button "Summary Prompt". Two texts: the daily one (fresh + recent -> day summary) and the 15-day one (day
summaries -> long-term note). {0} stands for the colonist, {1} for the list of memories. Both must stay in
the text. The built-in English ones ask for one short note in plain English, past tense, with names kept,
repeated chores merged, at most 45 (daily) or 35 (archive) words. Change the wording if you want another
voice - "write it in the first person, the way this colonist would grumble about their day" works.
"Reset to Default" brings the built-in ones back.
One request to the AI per colonist per day, and one per colonist every 15 days. They go through RimTalk's
AI settings unless you give this mod its own (Options > Mod Settings > RimTalk-Expand Memory).

IF YOU USED THE ORIGINAL (CHINESE) BUILD BEFORE: notes already written into your save stay as they were
written. Open "Summary Prompt" once, press "Reset to Default" and Save - your settings file still holds the
old Chinese instructions, and this replaces them. Old notes then fade out by themselves as the days go by,
or you delete them in the window. (RimTalk - Chat Orders & Colony Mind, a separate mod, can also tidy old
notes and have the AI translate old summaries in the background.)


5. SETTINGS WORTH KNOWING  (Options > Mod Settings > RimTalk-Expand Memory)
---------------------------------------------------------------------------
  Light / Balanced / Enhanced     3, 6 or 10 memories and 2, 4 or 6 knowledge entries per reply
                                  (about 250, 520 or 850 tokens added to every request)
  Advanced Settings...            how many memories each layer keeps, how fast they fade, when the daily
                                  summary runs, which kinds of memory are recorded (talks, deeds, combat)
Nothing there needs changing for the mod to work.


6. SMALL PRINT
--------------
- One two-character Chinese text is still in the program file on purpose: it only removes the word
    "currently" from the start of a Chinese job description and never matches English.
- Word lists the mod uses to guess what a talk is about (fight, work, feelings ...) had Chinese words in
    half of their places; those places now hold further English words. This only matters for the Preview
    and for knowledge; the memories given to the AI are picked by importance, age and pins.
- Languages\English\Keyed\RimTalk.xml (an older English file of the mod) has a broken line and is
    skipped by the game. It was left alone: nothing the mod shows comes from it.
- In the layer names, "Fresh / Recent / Day summaries / Long-term" are this build's words; the mod's
    own pages say ABM / SCM / ELS / CLPA. The window shows both.
- How it was made: the program file was rewritten with a tool that replaces text only; afterwards all
    1,311 pieces of program code in it were compared with the original, instruction for instruction, and
    are identical apart from the text. 151 automated checks then confirmed that every text the mod writes
    and later looks for again is still found (time marks, tags, join dates), that no word list has a
    doubled entry, and that every pattern and placeholder text still works.
- The names for the layers and the button texts are in Languages\English\Keyed\MemoryPatch.xml (plain
    text, one line per label) if you want them different; the summaries are steered by the Summary Prompt.
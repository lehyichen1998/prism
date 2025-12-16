"use client";

import { Button } from "@/components/ui/button";
import { ExceptionCode } from "@/types/enums/exceptionCode";
import { useId } from "react";

interface ErrorProps {
  message?: string;
  reset?: () => void;
  redirectTo?: string;
}

const errorMessages = [
  "The tech team is standing by to help. Try shooting them a message! Or shoot them a coffee!",
  "Stuck? Let the tech team work their magic. They're good at fixing bugs.",
  "Uh oh. Time to call in the experts - reach out to the tech team.",
  "Contact the tech team for assistance. Don't worry, they have seen it all",
  "The tech team loves a good challenge (and coffee!). Let them know about this bug!",
  "Problem? Ready to help: Your friendly neighborhood tech team",
  "Please contact the tech team for assistance. (Pro tip: They run on coffee and snacks. The more sugar content, the faster your bug gets fixed! 🍪)",
  "If in doubt, reach out! The tech team is always happy to help (especially if there’s coffee involved ☕).",
  "Glitches happen. Luckily, the tech team eats bugs for breakfast. Give them a shout!",
  "One does not simply ignore a bug. Call in the tech team for assistance!",
  "They say every bug is a hidden feature… but let’s not take chances. Contact the tech team!",
];

export default function ErrorComponent({
  message = "An unexpected error occurred",
  reset,
  redirectTo,
}: ErrorProps) {
  const id = useId();
  const numericId = id
    .split("")
    .reduce((acc, char) => acc + char.charCodeAt(0), 0);
  const randomMessage = errorMessages[numericId % errorMessages.length];

  let displayMessage =
    "Oops! Something went wrong. It's not you, it's us! Sorry 🫠";
  switch (message) {
    case ExceptionCode.ERROR_403:
      displayMessage =
        "Nice try! But you'll need to level up your permissions for this one. Maybe try bribing someone?";
      break;
    case ExceptionCode.ERROR_404:
      displayMessage =
        "Hmm... we couldn't find what you're looking for. Did it go on vacation?";
      break;
    case ExceptionCode.ERROR_504:
      displayMessage =
        "Looks like one or more trading servers are taking an unscheduled nap. Have you tried poking them with a stick? 😴";
      break;
  }

  function handleReset() {
    if (reset) {
      reset();
    }

    if (redirectTo) {
      window.location.href = redirectTo;
    }
  }

  return (
    <div className="mx-auto w-[40%]">
      <div className="flex h-[50vh] flex-col items-center justify-center gap-4">
        <div className="text-center">
          <h2 className="text-2xl font-bold tracking-tight text-destructive">
            {displayMessage}
          </h2>
          <p className="mt-4 text-muted-foreground">{randomMessage}</p>
        </div>
        {(reset || redirectTo) && (
          <Button onClick={handleReset} className="mt-4">
            Try again (DO NOT SPAM!)
          </Button>
        )}
      </div>
    </div>
  );
}

"use client";

import { addInterestRateConfiguration } from "@/actions/interest-rate-actions";
import { SubmitButton } from "@/components/SubmitButton";
import { DatePickerWrapper } from "@/components/ui/date-picker-wrapper";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { toast } from "@/components/ui/sonner";
import { useRouter } from "next/navigation";
import { useEffect } from "react";
import { useFormState } from "react-dom";

export const AddInterestRateForm = ({ onSubmit }: { onSubmit: () => void }) => {
  const router = useRouter();

  const handleSubmit = addInterestRateConfiguration.bind(null);

  // @ts-ignore
  const [formState, action] = useFormState(handleSubmit, {
    success: undefined,
    error: undefined,
    newPath: undefined,
  });

  useEffect(() => {
    if (formState.success) {
      toast.success("Success", {
        description: `Interest rate configuration successfully created.`,
      });

      if (formState.newPath) {
        router.push(formState.newPath);
      }
    } else if (formState.error) {
      toast.error("Something went wrong", {
        description: formState.error,
      });
    }

    if (formState.success !== undefined) {
      onSubmit();
    }
  }, [formState]);

  return (
    <form action={action} className={"flex flex-col gap-4"}>
      <div className="grid gap-4">
        <div className="flex flex-col gap-2">
          <Label className="font-semibold">Spread Group Name</Label>
          <Input name="spreadGroup" />
        </div>
        <div className="flex flex-col gap-2">
          <Label className="font-semibold">Annual Interest Rate</Label>
          <Input name="annualInterestRate" type="number" step={0.01} />
        </div>
        <div className="flex flex-col gap-2">
          <Label className="font-semibold">Effective From</Label>
          <DatePickerWrapper
            name="effectiveFrom"
            dateInput={new Date().toDateString()}
          />
        </div>
        <div className="flex flex-col gap-2">
          <Label className="font-semibold">Effective Until</Label>
          <DatePickerWrapper name="effectiveUntil" dateInput={null} />
        </div>
        <SubmitButton>Save</SubmitButton>
      </div>
    </form>
  );
};

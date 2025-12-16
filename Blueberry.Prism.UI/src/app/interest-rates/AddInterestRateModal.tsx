"use client";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "@/components/ui/dialog";
import { PlusIcon } from "@heroicons/react/24/outline";
import { useState } from "react";
import { AddInterestRateForm } from "./AddInterestRateForm";

export const AddInterestRateModal = () => {
  const [open, setOpen] = useState(false);

  return (
    <Dialog open={open} onOpenChange={setOpen}>
      <DialogTrigger asChild>
        <Button>
          <PlusIcon className="h-4 w-4 mr-2" />
          Add Interest Configuration
        </Button>
      </DialogTrigger>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Add Interest Rate Configuration</DialogTitle>
        </DialogHeader>
        <AddInterestRateForm onSubmit={() => setOpen(false)} />
      </DialogContent>
    </Dialog>
  );
};

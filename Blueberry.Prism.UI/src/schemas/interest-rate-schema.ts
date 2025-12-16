import { z } from "zod";

export const addInterestRateConfigurationSchema = z
  .object({
    spreadGroup: z.string().min(1, "Spread Group Name is required"),
    annualInterestRate: z.coerce
      .number()
      .min(0, "Annual Interest Rate must be a positive number"),
    effectiveFrom: z.string().min(1, "Effective From date is required"),
    effectiveUntil: z.string().nullable().optional(),
  })
  .refine(
    (data) => {
      if (!data.effectiveUntil) return true;
      return new Date(data.effectiveUntil) > new Date(data.effectiveFrom);
    },
    {
      message: "Effective Until date must be after Effective From date",
      path: ["effectiveUntil"],
    }
  )
  .refine(
    (data) => {
      return (
        new Date(data.effectiveFrom) >=
        new Date(new Date().setHours(0, 0, 0, 0))
      );
    },
    {
      message: "Effective From date cannot be in the past",
      path: ["effectiveFrom"],
    }
  );

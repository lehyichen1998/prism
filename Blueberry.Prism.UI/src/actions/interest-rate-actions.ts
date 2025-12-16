"use server";
import { handleApiError } from "@/lib/error-handling";
import { callBackend } from "./call-backend";
import { addInterestRateConfigurationSchema } from "@/schemas/interest-rate-schema";
import { revalidatePath } from "next/cache";
import { InterestRateConfiguration } from "@/types/interest-rate-configuration";

export const getInterestRates = async (historical: boolean) => {
  const response = await callBackend<any>({
    method: "GET",
    path: "interest-rates",
    params: {
      includeExpired: historical,
    },
  });

  if (!response.success) {
    handleApiError(response.error, "/interest-rates");
  }

  return response;
};

export const addInterestRateConfiguration = async (
  prevState: {
    error: string | undefined;
    success: boolean | undefined;
    newPath: string | undefined;
  },
  formData: FormData
) => {
  const validatedFields = addInterestRateConfigurationSchema.safeParse({
    spreadGroup: formData.get("spreadGroup"),
    annualInterestRate: formData.get("annualInterestRate"),
    effectiveFrom: formData.get("effectiveFrom"),
    effectiveUntil: formData.get("effectiveUntil"),
  });

  if (!validatedFields.success) {
    const errorMessages = Object.values(
      validatedFields.error.flatten().fieldErrors
    ).flat();
    console.log({ errorMessages });
    return {
      error: errorMessages.join(", "),
      success: false,
      newPath: undefined,
    };
  }

  const response = await callBackend<InterestRateConfiguration>({
    method: "POST",
    path: "interest-rates",
    body: validatedFields.data,
  });

  if (!response.success) {
    return {
      error: response.error,
      success: false,
      newPath: undefined,
    };
  }

  revalidatePath("/interest-rates");

  return {
    error: undefined,
    success: true,
    newPath: `/interest-rates`,
  };
};

export const deleteInterestRateConfiguration = async (id: string) => {
  const response = await callBackend<InterestRateConfiguration>({
    method: "DELETE",
    path: `interest-rates/${id}`,
  });

  if (!response.success) {
    handleApiError(response.error, "/interest-rates");
  }

  revalidatePath("/interest-rates");

  return {
    error: undefined,
    success: true,
    newPath: `/interest-rates`,
  };
};

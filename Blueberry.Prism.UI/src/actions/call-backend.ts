"use server";

import { ExceptionCode } from "@/types/enums/exceptionCode";
import { getSession, Session } from "@auth0/nextjs-auth0";

interface SharedProps {
  path: string;
  params?: Record<string, any>;
  tags?: string[];
  responseType?: "string" | "object" | "blob";
}

interface GetProps {
  method: "GET";
  responseType?: "string" | "object" | "blob";
  body?: never;
}

interface PostProps {
  method: "POST";
  body?: Record<string, any>;
}

interface PatchProps {
  method: "PATCH";
  body?: Record<string, any>;
}

interface DeleteProps {
  method: "DELETE";
  body?: never;
}

type Props = SharedProps & (GetProps | PostProps | PatchProps | DeleteProps);

type ApiSuccessResponse<T> = {
  success: true;
  data?: T | null | string | Response;
  error?: never;
};

type ApiErrorResponse = {
  success: false;
  data?: never;
  error: string;
};

export type ApiResponse<T> = ApiSuccessResponse<T> | ApiErrorResponse;

export const callBackend = async <T extends object | string>(
  props: Props
): Promise<ApiResponse<T>> => {
  const { accessToken } = (await getSession()) as Session;
  const { path, method, body, tags, params, responseType = "object" } = props;

  let url = `${process.env.API_URL}/${path}`;
  if (params) {
    url += "?" + new URLSearchParams(params).toString();
  }

  try {
    const response = await fetch(url, {
      method,
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${accessToken}`,
      },
      cache: "no-store",
      ...(body && { body: JSON.stringify(body) }),
      ...(tags && {
        next: {
          tags,
        },
      }),
    });

    if (!response.ok) {
      const responseClone = response.clone();
      const errorResponse = await handleErrorResponse(responseClone);
      return {
        success: false,
        error: errorResponse,
      };
    }

    if (response.status === 204) {
      return {
        success: true,
        data: null,
      };
    }

    if (responseType === "blob") {
      return {
        success: true,
        data: response,
      };
    }

    return {
      success: true,
      data:
        responseType === "string"
          ? await response.text()
          : ((await response.json()) as T),
    };
  } catch (error: any) {
    return {
      success: false,
      error: error.message
        ? `Network error: ${error.message}`
        : "An unexpected error occurred",
    };
  }
};

async function handleErrorResponse(response: Response) {
  if (response.status === 400) {
    const responseClone = response.clone();
    try {
      const { title, message } = await response.json();

      if (title === "One or more validation errors occurred.") {
        return "One or more fields are invalid.";
      }

      return message ?? "An unexpected error occurred.";
    } catch (error) {
      try {
        const text = await responseClone.text();
        const formattedText = await formatResponseText(text);
        console.error("Failed to parse JSON:", error);
        return formattedText ?? "An unexpected error occurred.";
      } catch (textError) {
        console.error("Failed to parse response as text:", textError);
        return "An unexpected error occurred while processing the response.";
      }
    }
  }

  if (response?.status === 500) {
    return ExceptionCode.ERROR_500;
  }

  if (response?.status === 504) {
    return ExceptionCode.ERROR_504;
  }

  const errorText = await response.text();
  const formattedText = await formatResponseText(errorText);
  const errorMessage = `Server error: ${response.status} - ${formattedText}`;

  if (response?.status === 403) {
    return ExceptionCode.ERROR_403;
  }

  return errorMessage;
}

async function formatResponseText(text: string) {
  // Add exception code mappping
  return text;
}

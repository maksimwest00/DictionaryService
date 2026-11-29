"use client";

import { Button } from "@/shared/ui/shadcn/button";

type DataStateProps = {
  isError: boolean;
  errorMessage?: string;
  isEmpty: boolean;
  emptyText: string;
  errorTitle: string;
  onRetry: () => void;
  children: React.ReactNode;
};

export function DataState({
  isError,
  errorMessage,
  isEmpty,
  emptyText,
  errorTitle,
  onRetry,
  children,
}: DataStateProps) {
  if (isError) {
    return (
      <div className="flex flex-col items-start gap-4 rounded-xl border border-red-200 bg-red-50 p-6">
        <div className="flex flex-col gap-1">
          <h2 className="text-lg font-medium text-red-800">{errorTitle}</h2>
          {errorMessage && (
            <p className="text-sm text-red-700">{errorMessage}</p>
          )}
        </div>
        <Button variant="destructive" onClick={onRetry}>
          Повторить
        </Button>
      </div>
    );
  }

  if (isEmpty) {
    return <p className="text-sm text-gray-500">{emptyText}</p>;
  }

  return <>{children}</>;
}

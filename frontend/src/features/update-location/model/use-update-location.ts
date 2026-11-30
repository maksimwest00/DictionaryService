import { locationCommands } from "@/entities/location";
import { QUERY_KEYS } from "@/entities/location/query-keys";
import { useQueryClient, useMutation } from "@tanstack/react-query";
import { UseFormSetError } from "react-hook-form";
import { toast } from "sonner";
import { handleFormError } from "@/shared/lib/handle-form-error";
import { LOCATION_ERROR_FIELD_MAP } from "@/features/create-location/error-field-map";
import { UpdateLocationFormValues } from "../api/schemas";

export const useUpdateLocation = (options?: {
  onSuccess?: () => void;
  setError?: UseFormSetError<UpdateLocationFormValues>;
}) => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      request,
    }: {
      id: string;
      request: UpdateLocationFormValues;
    }) => locationCommands.updateLocation(id, request),
    onSettled: async () => {
      await queryClient.invalidateQueries({
        queryKey: [QUERY_KEYS.LOCATIONS],
      });
    },
    onSuccess: async () => {
      toast.success("Локация обновлена");
      options?.onSuccess?.();
    },
    onError: (error) => {
      if (options?.setError) {
        handleFormError(error, options.setError, LOCATION_ERROR_FIELD_MAP);
      } else {
        toast.error(
          error instanceof Error ? error.message : "Неизвестная ошибка",
        );
      }
    },
  });
};

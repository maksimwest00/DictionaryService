import { Button } from "@/shared/ui/shadcn/button";
import { Trash2 } from "lucide-react";
import { useDeleteLocation } from "../model/use-delete-location";

export const DeleteLocation = ({ id }: { id: string }) => {
  const mutation = useDeleteLocation();

  return (
    <>
      <Button
        variant="destructive"
        size="icon"
        onClick={() => {
          if (window.confirm("Удалить локацию?")) {
            mutation.mutate(id);
          }
        }}
        disabled={mutation.isPending}
      >
        <Trash2 className="h-4 w-4" />
      </Button>
    </>
  );
};

import { DeleteLocation } from "@/features/delete-location";
import { LocationListItemResponse } from "../schemas";
import { UpdateLocationDialog } from "@/features/update-location";

export const LocationCard = ({
  location,
}: {
  location: LocationListItemResponse;
}) => {
  return (
    <>
      <article className="flex flex-col gap-3 rounded-xl border border-gray-200 bg-white p-5 shadow-sm transition hover:shadow-md">
        <h2 className="text-lg font-medium">{location.name}</h2>

        <p className="text-sm text-gray-600">
          {location.address.city}, {location.address.street}, д.{" "}
          {location.address.building}
          {location.address.roomNumber
            ? `, пом. ${location.address.roomNumber}`
            : ""}
        </p>

        <div className="mt-auto flex items-center justify-between text-xs text-gray-500">
          <span>Отделов: {location.departmentCount}</span>
          <span>
            Создано: {new Date(location.createdAt).toLocaleDateString("ru-RU")}
          </span>
        </div>
        <DeleteLocation id={location.id} />
        <UpdateLocationDialog location={location} />
      </article>
    </>
  );
};

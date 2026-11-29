"use client";

import { useLocationsList } from "../model/use-locations-list";
import { DataState } from "@/shared/ui/custom/data-state";
import { Spinner } from "@/shared/ui/shadcn/spinner";
import { LocationCard } from "@/entities/location/ui/location-card";

export const LocationsList = () => {
  const {
    locations,
    isPending,
    isSuccess,
    error,
    isError,
    refetch,
    isFetchingNextPage,
    cursorRef,
  } = useLocationsList();

  if (isPending) {
    return (
      <div className="flex justify-center py-4">
        <Spinner />
      </div>
    );
  }

  return (
    <>
      <DataState
        isError={isError}
        errorMessage={error?.message}
        errorTitle="Не удалось загрузить локации"
        isEmpty={isSuccess && locations.length === 0}
        emptyText="Локации не найдены."
        onRetry={() => refetch()}
      >
        <div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3">
          {locations.map((location) => (
            <LocationCard key={location.id} location={location} />
          ))}
        </div>
      </DataState>
      <div ref={cursorRef} className="flex justify-center py-4">
        {isFetchingNextPage && <Spinner />}
      </div>
    </>
  );
};

import {Suspense} from "react";
import Listings from "@/features/listings/Listings";
import {AppPagination} from "@/components/ui/app-pagination";
import {getListings} from "@/features/listings/actions";
import EmptyState from "@/components/EmptyState";
import Filters from "@/features/listings/Filters";

export default function Home({searchParams}: PageProps<"/">) {
    return (
        <div className='flex flex-col flex-1'>
            <Suspense fallback={<p className='text-muted-foreground'>Loading auctions...</p>}>
                <ListingResults searchParams={searchParams}/>
            </Suspense>
        </div>
    );
}

async function ListingResults({searchParams}: Pick<PageProps<"/">, 'searchParams'>) {
    const params = await searchParams;
    const result = await getListings(params);
    
    
    if (!result.ok) throw new Error(result.error);


    return (
        <div className='flex flex-col flex-1'>
            <Filters/>
            {
                result.data.totalCount === 0 ? (
                    <div className='flex flex-1 justify-center items-center'>
                        <EmptyState/>
                    </div>
                ) : (
                    <>
                        <Listings auctions={result.data.results}/>
                        <AppPagination
                            page={Number(params["pageNumber"]) || 1}
                            pageSize={Number(params["pageSize"]) || 8}
                            totalCount={result.data.totalCount}
                        />
                    </>
                )
            }
        </div>
    );
}

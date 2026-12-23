import {Suspense} from "react";
import {getBidsForListing, getListingDetails} from "@/features/listings/actions";
import {notFound} from "next/navigation";
import CountdownTimer from "@/features/listings/CountdownTimer";
import CardImage from "@/features/listings/CardImage";
import MetaCard from "@/features/listings/details/MetaCard";
import {getCurrentUser} from "@/lib/auth";
import Link from "next/link";
import {buttonVariants} from "@/components/ui/button";
import DeleteButton from "@/features/listings/details/DeleteButton";
import BidPanel from "@/features/listings/details/BidPanel";
import AuctionStatusProvider from "@/contexts/AuctionStatusContext";

export default function ListingDetailedPage({params}: PageProps<"/listings/[id]">) {
    return (
        <Suspense fallback={<p className='text-muted-foreground'>Loading auction...</p>}>
            <ListingDetails params={params}/>
        </Suspense>
    );
}

async function ListingDetails({params}: Pick<PageProps<"/listings/[id]">, 'params'>) {
    const {id} = await params;
    const user = await getCurrentUser();
    const result = await getListingDetails(id);
    const bidResult = await getBidsForListing(id);


    if (!result.ok) {
        if (result.status === 404) notFound();
        throw new Error(result.error);
    }

    if (!bidResult.ok) throw new Error(bidResult.error);

    const {data: auction} = result;
    const {data: bids} = bidResult;

    return (
        <AuctionStatusProvider>
            <div className='flex flex-col'>
                <div className='flex justify-between'>
                    <div className='flex items-center gap-3'>
                        <h3 className='text-2xl font-semibold'>
                            {auction.make} {auction.model}
                        </h3>
                        {user?.username === auction.seller && (
                            <>
                                <Link
                                    href={`/listings/${auction.id}/edit`}
                                    className={buttonVariants({variant: 'outline'})}
                                >
                                    Edit listing
                                </Link>
                                <DeleteButton auction={auction} />
                            </>

                        )}
                    </div>

                    <div className='flex items-center gap-3'>
                    <span className='text-muted-foreground uppercase'>
                        Time remaining
                    </span>
                        <CountdownTimer auctionEnd={auction.auctionEnd}/>
                    </div>
                </div>
                <div className='flex gap-6 mt-3'>
                    <div className='flex w-1/2 flex-col'>
                        <CardImage imageUrl={auction.imageUrl} thumbnail={false}/>
                        <div className='flex flex-col gap-3 mt-3'>
                            <div className='flex gap-3'>
                                <MetaCard label='Mileage' value={auction.mileage}/>
                                <MetaCard label='Color' value={auction.color}/>
                                <MetaCard label='Year' value={auction.year}/>
                                <MetaCard label='Seller' value={auction.seller}/>
                            </div>
                            <MetaCard label='Description' value={auction.description}/>
                        </div>
                    </div>
                    <div className='flex flex-col w-1/2'>
                        <BidPanel bids={bids} auction={auction} />
                    </div>

                </div>
            </div>
        </AuctionStatusProvider>

    );
}
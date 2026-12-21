import AuctionCard from "@/features/listings/AuctionCard";
import {getListings} from "@/features/listings/actions";
import {Auction} from "@/lib/types";

type Props = {
    auctions: Auction[];
}
export default async function Listings({auctions}: Props) {
    return (
        <div className='grid grid-cols-4 gap-4'>
            {auctions.map(auction => (
                <AuctionCard auction={auction} key={auction.id}/>
            ))}
        </div>
    );
}
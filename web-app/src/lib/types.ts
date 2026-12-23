export type PagedResult<T> = {
    results: T[]
    pageCount: number
    totalCount: number
}

export type Auction = {
    id: string
    reservePrice: number
    seller: string
    winner?: string
    soldAmount: number
    currentHighBid: number
    createdAt: string
    updatedAt: string
    auctionEnd: string
    status: string
    make: string
    model: string
    color: string
    description: string
    year: number
    mileage: number
    imageUrl: string
}


export type ListingSearchParams = {
    pageNumber?: string | string[];
    pageSize?: string | string[];
    searchTerm?: string | string[];
    orderBy?: string | string[];
    filterBy?: string | string[];
    seller?: string;
    winner?: string;
}

export type Bid = {
    id: string
    auctionId: string
    bidder: string
    bidTime: string
    amount: string
    bidStatus: string
}
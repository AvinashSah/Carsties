Alter Table auctions
Alter column auctionend Type timestamptz using auctionend AT TIME ZONE  'UTC';


Alter Table bids
    Alter column bidtime Type timestamptz using bidtime AT TIME ZONE  'UTC';
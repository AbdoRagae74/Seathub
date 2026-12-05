5/12/2026


### Done 
GET /api/events 
GET /api/events/{id:guid} 
when using get /api/events/not-guid I get 404 also but empty response 
that's becuase the expected response is Event but I only return string says can't find  <== XX
It's because the method expects Guid as input but when sending non guid id the route itself isn't found

static  `List<T>` is **not thread-safe**: two concurrent POSTs can corrupt it.
data is lost on restart server 

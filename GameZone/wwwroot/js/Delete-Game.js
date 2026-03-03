document.querySelector(".games-table").addEventListener("click", e => {
   if (e.target.classList.contains("delete-game")) {
      e.preventDefault();

      const swal = Swal.mixin({
         customClass: {
            confirmButton: "btn btn-danger mx-2",
            cancelButton: "btn btn-light"
         },
         buttonsStyling: false
      });

      swal.fire({
         title: "Are you sure?",
         text: "You won't be able to revert this!",
         icon: "warning",
         showCancelButton: true,
         confirmButtonText: "Yes, delete it!",
         cancelButtonText: "No, cancel!",
         reverseButtons: true
      }).then((result) => {
         if (result.isConfirmed) {
            fetch(`Games/Delete/${e.target.dataset.game_id}`, {
               method: 'DELETE', // Specify the method
            })
               .then(response => {
                  if (!response.ok) {
                     // Handle HTTP errors (e.g., 404 Not Found, 500 Server Error)
                     throw new Error('Network response was not ok: ' + response.statusText);
                  }
                  // Most DELETE requests return a 204 No Content response, which has no body.
                  // If the API returns JSON data, you can parse it here.
                  // return response.json(); 
               })
               .then(data => {
                  swal.fire({
                     title: "Deleted!",
                     text: "Your file has been deleted.",
                     icon: "success"
                  });
                  // Handle successful deletion (if the API returns data)
                  e.target.closest("tr").remove();
               })
               .catch(error => {
                  swalWithBootstrapButtons.fire({
                     title: "Oops!",
                     text: "Something went wrong.",
                     icon: "error"
                  });
               });

            
         }
      });


      
   }
});
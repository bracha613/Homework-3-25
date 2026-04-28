$(() => {
    let num = 1;
    $("#add-row").on("click", function () {
        $("#people-rows").append(`<div class="row mt-2">
                <p>${num + 1})</p>
                <div class="col-md-4">					
                    <input class="form-control" type="text" name="people[${num}].firstname" placeholder="First Name"/>
                </div>
                <div class="col-md-4">
                    <input class="form-control" type="text" name="people[${num}].lastname" placeholder="Last Name"/>
                </div>
                <div class="col-md-2">
                    <input class="form-control" type="text" name="people[${num}].age" placeholder="Age"/>
                </div>
            </div>`);
        num++;
    });
});
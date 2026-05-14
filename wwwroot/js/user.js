$(document).ready(function () {
    console.log('js work');
    GetCountry()
    $('#country').on('change', GetState);
    $('#state').on('change', GetCity);
});

function AjaxRequest(url, type, data, success)
{
    $.ajax({
        url: url,
        type: type,
        data: type === 'GET' ? null : JSON.stringify(data),
        success: function (response) {
            if (success) success(response);
        },
        error: function (xhr, status, error) {
            console.log(error);
        }
    });
}

function Create()
{
    var data = {
        id: $('#Id').val(),
        name: $('#userName').val(),
        email: $('#email').val(),
        address: $('#address').val(),
        city: $('#city').val(),
        state: $('#state').val(),
        country: $('#country').val(),
        email : $('#email').val()
    }
    if (data.id === null || data.id.trim() === '' || data.id === undefined) {
        type = 'POST';
        url = '/User/'
    }
    else {
        type = 'PUT';
        url = '/User/';
    }
    AjaxRequest(url, type, data, function (result) {
        if (result.success) {
            var usermodelinstance = document.getElementById('#user-form-modal');
            var usermodel = bootstrap.Modal.getInstance(usermodelinstance);
            usermodel.hide();
        }
        else {
            err: function Error(err) {
                console.log(err);
            }
        }
    })
}

function GetCountry() {

    $('#country').append('<option>Slect A Country</option>');
    AjaxRequest('/Cascading/CountryAll/', 'GET', {}, function (result) {
        if (result.success)
        {
            console.log(result.data);
            $.each(result.data, function (i, item) {
                var optionData = '<option value="' + item.id + '">' + item.countryName + '</option>';
                $('#country').append(optionData);
            });
        }
    });
}

function GetState()
{
    state = $('#state').val();
    var countryId = $(this).val();
    $('#state').append('<option>Select A State</option>');
    AjaxRequest('/Cascading/StateBy' + countryId, 'GET', {}, function (result) {
        console.log(result.data);
        $.each(result.data, function (i, item) {
            var optiondata = '<option value = "' + item.id + '">' + item.stateName + '</option>'
            $('#state').append(optiondata);
        })
    });
}

function GetCity() {
    city = $('#city').val();
    stateId = $(this).val();
    $('#city').append('<option>Select A City</option>');
    AjaxRequest('/Cascading/CityBy' + stateId, 'GET', {}, function (result) {
        $.each(result.data, function (i, item) {
            var optiondata = '<option value = "' + item.id + '">' + item.cityName + '</option>'
            $('#city').append(optiondata);
        });
    });
}
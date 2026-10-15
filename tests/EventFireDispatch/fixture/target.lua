-- TEST ONLY. No game APIs, player mutation, network output or production watch.
fixture_calls = {}
fixture_count = 0

function fixture_record(data, para)
    if type(data) ~= "table" or type(para) ~= "table" then
        error("fixture_requires_two_tables")
    end
    fixture_count = fixture_count + 1
    fixture_calls[fixture_count] = {
        data = data,
        para = para,
        tag = para[2],
        player_index = PlayerIndex,
    }
end

function fixture_record_then_error(data, para)
    fixture_record(data, para)
    error("fixture_handler_error_after_write")
end

function fixture_reset()
    fixture_calls = {}
    fixture_count = 0
end

function fixture_assert_call(index, data_key, payload, registered_key, tag)
    local item = fixture_calls[index]
    if not item or item.data[1] ~= data_key or item.data[2] ~= payload
        or item.para[1] ~= registered_key or item.para[2] ~= tag then
        error("fixture_record_mismatch")
    end
end

function fixture_assert_count(expected)
    if fixture_count ~= expected then error("fixture_count_mismatch") end
end

function fixture_assert_frequency_pair()
    fixture_assert_count(2)
    local a,b = fixture_calls[1],fixture_calls[2]
    if not ((a.tag == "freq2" and b.tag == "freq3")
        or (a.tag == "freq3" and b.tag == "freq2")) then
        error("fixture_frequency_tag_set")
    end
    for i=1,2 do
        local item = fixture_calls[i]
        if item.data[1] ~= 6 or item.data[2] ~= "freq_payload"
            or not (item.para[1] == 2 or item.para[1] == 3) then
            error("fixture_frequency_payload")
        end
    end
end

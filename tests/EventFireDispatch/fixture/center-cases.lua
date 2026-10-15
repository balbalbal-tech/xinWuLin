-- TEST ONLY. Runs the actual EventImpl methods against non-game target VMs.
-- Required real bridge: initialized definitions, GetTeamSize no-Player branch,
-- SendScript2VM execution, fixed serializer and diagnostics.
local target = "\\fixture\\event_target.lua"
PlayerIndex = 0

function fixture_center_expect(value, expected, label)
    if value ~= expected then error("fixture_center_" .. label) end
end

function fixture_center_exact_any()
    local t,e,f,n,d = EventImpl.trigger_cnt,EventImpl.exec_cnt,
        EventImpl.fire_cnt,EventImpl.fire_none_talk_cnt,EventImpl.dispatch_cnt
    watch_event("event_server_new_day", target, "fixture_record", 7, "exact")
    watch_event("event_server_new_day", target, "fixture_record", "", "any")
    fire_event("event_server_new_day", 7, "payload")
    fixture_center_expect(EventImpl.trigger_cnt,t+2,"trigger")
    fixture_center_expect(EventImpl.exec_cnt,e+2,"exec")
    fixture_center_expect(EventImpl.fire_cnt,f+1,"fire")
    fixture_center_expect(EventImpl.fire_none_talk_cnt,n+1,"non_talk")
    fixture_center_expect(EventImpl.dispatch_cnt,d+1,"dispatch")
end

function fixture_center_wildcard_only()
    fire_event("event_server_new_day", 8, "payload")
end

function fixture_center_frequency()
    watch_event("event_server_tick_minute", target, "fixture_record", 2, "freq2")
    watch_event("event_server_tick_minute", target, "fixture_record", 3, "freq3")
    fire_event("event_server_tick_minute", 6, "freq_payload")
end

function fixture_center_frequency_one()
    fire_event("event_server_tick_minute", 4, "freq_payload")
end

function fixture_center_handler_error()
    local t,e,f,n,d = EventImpl.trigger_cnt,EventImpl.exec_cnt,
        EventImpl.fire_cnt,EventImpl.fire_none_talk_cnt,EventImpl.dispatch_cnt
    watch_event("event_server_start", target, "fixture_record_then_error", 11, "error")
    watch_event("event_server_start", target, "fixture_record", 12, "after_error")
    fire_event("event_server_start", 9, "error_payload")
    -- Original native SendScript2VM logs target Lua failure and returns zero
    -- Lua results. The original watcher ignores that result and continues.
    fixture_center_expect(EventImpl.trigger_cnt,t+2,"error_trigger")
    fixture_center_expect(EventImpl.exec_cnt,e+2,"error_exec")
    fixture_center_expect(EventImpl.fire_cnt,f+1,"error_fire")
    fixture_center_expect(EventImpl.fire_none_talk_cnt,n+1,"error_non_talk")
    fixture_center_expect(EventImpl.dispatch_cnt,d+1,"error_dispatch")
end

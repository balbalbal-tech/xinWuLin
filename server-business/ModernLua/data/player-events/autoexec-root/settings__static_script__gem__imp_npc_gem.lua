Include("\\script\\system_switch_config.lua")
Include("\\settings\\static_script\\gem\\imp_item_gem_box.lua")

SZ_NPC_NAME = "扶摇子"
function gem_OnServerStart()
--	local npcIndex1 = CreateNpc("麒麟斋颜希尹", "完颜希尹", 350,1381,3017)
--	SetNpcScript(npcIndex1, "\\settings\\static_script\\gem\\imp_npc_gem.lua")
end

function main(bTag)
	return gemNpcTalkMain(bTag)
end

function gemNpcTalkMain()
	if IsGemSystemOpen(2) ~= 1 then
		return
	end
	local nG,nD,nP = 2, 103, 240
	if BigGetItemCount(nG,nD,nP) == 0 then
		local nRetCode, nItem = AddItem(nG,nD,nP, 1);
		if nRetCode == 1 then
			Msg2Player(format("您获得了[%s]×1", g_szItemNameGemBox));
		end
	end
	
	local szTitle = format("%s：%s", SZ_NPC_NAME, "来来来，少年人，老头子与你说道说道。数十年来，夜则观星，昼则观目。方知天人交感在星在辰，若以星辰演化，则可兵强甲利。我朝妖星隐伏于紫微之垣，帝星将落，祸乱起于东北此天下合谋，内乱外兵之象。正是借由星辰之力国威扶正之时")
	local tbSay = {}

	tinsert(tbSay, format("%s/_open_gem_box_from_npc", "打开星玉袋"))
	tinsert(tbSay, format("%s/_gemOp_OpenHole", "开启星玉插槽"))
	tinsert(tbSay, format("%s/_gemOp_InsertGem", "镶嵌星玉"))
	tinsert(tbSay, format("%s/_getGemBox", "领取星玉袋"))
--	tinsert(tbSay, format("%s/_gemOp_RemoveGem", "宝石拆解"))
	--tinsert(tbSay, format("%s/_open_gem_shop", "宝石商店"))
--	tinsert(tbSay, format("%s/_open_gem_lucky_box", "幸运宝箱"))
	tinsert(tbSay, format("%s/nothing", "结束对话"))

	Say(szTitle, getn(tbSay), tbSay)
end

function _open_gem_shop()
	SendScript2Client(format("Open([[EquipShop]], %d, [[%s]]);", 3046, "星玉商店"));
end

function _open_gem_lucky_box()
	SendScript2Client("Open[[luckybox]]");	
end

function _open_gem_box_from_npc()
	OnOpen_GemBox_FromNpc()
end

function _getGemBox()
	local nG,nD,nP = 2, 103, 240
	if BigGetItemCount(nG,nD,nP) ~= 0 then
		Talk(1, "", format("您已经有了[%s]", g_szItemNameGemBox));
		return
	end
	local nRetCode, nItem = AddItem(nG,nD,nP, 1);
	if nRetCode == 1 then
		Msg2Player(format("您获得了[%s]×1", g_szItemNameGemBox));
	end
end

function _gemOp_OpenHole()
	SendScript2Client(format("Open([[CommonEnhanceItem]], %d);", 5));
end

function _gemOp_InsertGem()
	SendScript2Client(format("Open([[CommonEnhanceItem]], %d);", 8));
end

function _gemOp_RemoveGem()
	SendScript2Client(format("Open([[CommonEnhanceItem]], %d);", 11));
end

function nothing()
end

using System.Text;
using CodeShare;

public class TextMgr
{
	public static string GetInitText(uint id)
	{
		return InitText.Instance.GetText(id);
	}

	public static string GetText(uint id, STRING_TEXT_TYPE type)
	{
		return DBMgr.Instance.GetText(id, type);
	}

	public static string GetText(uint id, DESIGN_TEXT_TYPE type)
	{
		return DBMgr.Instance.GetText(id, (STRING_TEXT_TYPE)type);
	}

	public static string GetText(ulong textId)
	{
		return DBMgr.Instance.GetText(textId);
	}

	public static string GetText4UI(Text4UI uiTextId)
	{
		return DBMgr.Instance.GetText((uint)uiTextId, STRING_TEXT_TYPE.CLIENT_TEXT);
	}

	public static string GetText4UI(uint uiTextId)
	{
		return DBMgr.Instance.GetText(uiTextId, STRING_TEXT_TYPE.CLIENT_TEXT);
	}

	public static string GetText4Error(uint errCode)
	{
		return DBMgr.Instance.GetText(errCode, STRING_TEXT_TYPE.ERROR_TEXT);
	}

	public static string Format(Text4UI uiTextId, object arg0)
	{
		return StringBuilderManager.Format(GetText4UI(uiTextId), arg0);
	}

	public static string Format(Text4UI uiTextId, object arg0, object arg1)
	{
		return StringBuilderManager.Format(GetText4UI(uiTextId), arg0, arg1);
	}

	public static string Format(Text4UI uiTextId, object arg0, object arg1, object arg2)
	{
		return StringBuilderManager.Format(GetText4UI(uiTextId), arg0, arg1, arg2);
	}

	public static string Format(Text4UI uiTextId, params object[] args)
	{
		return StringBuilderManager.Format(GetText4UI(uiTextId), args);
	}

	public static string GetMapName(uint mapId)
	{
		return DBMgr.Instance.GetText(mapId, STRING_TEXT_TYPE.MAP_NAME);
	}

	public static string GetZoneName(uint zoneId)
	{
		return DBMgr.Instance.GetText(zoneId, STRING_TEXT_TYPE.ZONE_NAME);
	}

	public static string GetTeleportName(uint tpId)
	{
		return DBMgr.Instance.GetText(tpId, STRING_TEXT_TYPE.TELEPORT_NAME);
	}

	public static string GetLandmarkName(uint lmId)
	{
		return DBMgr.Instance.GetText(lmId, STRING_TEXT_TYPE.LANDMARK_NAME);
	}

	public static string GetCharMiniMapName(uint charTypeId)
	{
		return DBMgr.Instance.GetText(charTypeId, STRING_TEXT_TYPE.CHAR_MINIMAP_NAME);
	}

	public static string GetCharTitle(uint charTypeId)
	{
		return DBMgr.Instance.GetText(charTypeId, STRING_TEXT_TYPE.CHAR_TITLE);
	}

	public static string GetCharName(uint charTypeId)
	{
		return DBMgr.Instance.GetText(charTypeId, STRING_TEXT_TYPE.CHAR_NAME);
	}

	public static string GetCharDesc(uint charTypeId)
	{
		return DBMgr.Instance.GetText(charTypeId, STRING_TEXT_TYPE.CHAR_DESC);
	}

	public static string GetSObjMiniMapName(uint sobjTypeId)
	{
		return DBMgr.Instance.GetText(sobjTypeId, STRING_TEXT_TYPE.SOBJ_MINIMAP_NAME);
	}

	public static string GetSObjTitle(uint sobjTypeId)
	{
		return DBMgr.Instance.GetText(sobjTypeId, STRING_TEXT_TYPE.SOBJ_TITLE);
	}

	public static string GetSObjName(uint sobjTypeId)
	{
		return DBMgr.Instance.GetText(sobjTypeId, STRING_TEXT_TYPE.SOBJ_NAME);
	}

	public static string GetSObjDesc(uint sobjTypeId)
	{
		return DBMgr.Instance.GetText(sobjTypeId, STRING_TEXT_TYPE.SOBJ_DESC);
	}

	public static string GetQuestName(uint questTypeID)
	{
		return DBMgr.Instance.GetText(questTypeID, STRING_TEXT_TYPE.QUEST_NAME);
	}

	public static string GetQuestDesc(uint questTypeID)
	{
		return DBMgr.Instance.GetText(questTypeID, STRING_TEXT_TYPE.QUEST_DESC);
	}

	public static string GetQuestIntro(uint questTypeID)
	{
		return DBMgr.Instance.GetText(questTypeID, STRING_TEXT_TYPE.QUEST_INTRO);
	}

	public static string GetQuestPrompt(uint questTypeID)
	{
		return DBMgr.Instance.GetText(questTypeID, STRING_TEXT_TYPE.QUEST_PROMPT);
	}

	public static string GetQuestLabel(uint questTypeID)
	{
		return DBMgr.Instance.GetText(questTypeID, STRING_TEXT_TYPE.QUEST_LABEL);
	}

	public static string GetQuestDone(uint questTypeID)
	{
		return DBMgr.Instance.GetText(questTypeID, STRING_TEXT_TYPE.QUEST_DONE);
	}

	public static string GetQuestNotDone(uint questTypeID)
	{
		return DBMgr.Instance.GetText(questTypeID, STRING_TEXT_TYPE.QUEST_NOT_DONE);
	}

	public static string GetQuestCustomize(uint questTypeID)
	{
		return DBMgr.Instance.GetText(questTypeID, STRING_TEXT_TYPE.QUEST_CUSTOMIZE);
	}

	public static string GetQuestTraceBar(uint questTypeID)
	{
		return DBMgr.Instance.GetText(questTypeID, STRING_TEXT_TYPE.QUEST_TRACE_BAR);
	}

	public static string GetQuestTraceBarTail(uint questTypeID)
	{
		return DBMgr.Instance.GetText(questTypeID, STRING_TEXT_TYPE.QUEST_TRACE_BAR_TAIL);
	}

	public static string GetItemName(uint itemTypeID)
	{
		return DBMgr.Instance.GetText(itemTypeID, STRING_TEXT_TYPE.ITEM_NAME);
	}

	public static string GetItemDesc(uint itemTypeID)
	{
		return DBMgr.Instance.GetText(itemTypeID, STRING_TEXT_TYPE.ITEM_DESC);
	}

	public static string GetAttribute(uint attributeID)
	{
		return DBMgr.Instance.GetText(2000000 + attributeID);
	}

	public static string GetSpellName(uint spellID)
	{
		return DBMgr.Instance.GetText(spellID, STRING_TEXT_TYPE.SPELL_NAME);
	}

	public static string GetSpellDesc(uint spellID)
	{
		return DBMgr.Instance.GetText(spellID, STRING_TEXT_TYPE.SPELL_DESC);
	}

	public static string GetSpellDetail(uint spellID)
	{
		return DBMgr.Instance.GetText(spellID, STRING_TEXT_TYPE.SPELL_DETAIL);
	}

	public static string GetSpellLevelName(uint spellLevelID)
	{
		return DBMgr.Instance.GetText(spellLevelID, STRING_TEXT_TYPE.SPELL_LEVEL_NAME);
	}

	public static string GetBuffName(uint spellLevelEffectID)
	{
		return DBMgr.Instance.GetText(spellLevelEffectID, STRING_TEXT_TYPE.BUFF_NAME);
	}

	public static string GetBuffDesc(uint spellLevelEffectID)
	{
		return DBMgr.Instance.GetText(spellLevelEffectID, STRING_TEXT_TYPE.BUFF_DESC);
	}

	public static string GetGameTime(uint dialogueId)
	{
		return DBMgr.Instance.GetText(dialogueId, STRING_TEXT_TYPE.GAME_TIME);
	}

	public static string GetDialogue(uint dialogueId)
	{
		return DBMgr.Instance.GetText(dialogueId, STRING_TEXT_TYPE.DIALOGUE);
	}

	public static string GetQuestion(uint questionId)
	{
		return DBMgr.Instance.GetText(questionId << 8, STRING_TEXT_TYPE.QUESTION);
	}

	public static string GetQuestionOption(uint questionId, uint optionId)
	{
		return DBMgr.Instance.GetText((questionId << 8) + optionId, STRING_TEXT_TYPE.QUESTION);
	}

	public static string GetQuestLeftId(uint questLeftId)
	{
		return GetText(questLeftId, DESIGN_TEXT_TYPE.QuestLeftId);
	}

	public static string GetCardBookName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.CARD_BOOK_NAME);
	}

	public static string GetCardBookDesc(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.CARD_BOOK_DESC);
	}

	public static string GetCardBookSource(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.CARD_BOOK_SOURCE);
	}

	public static string GetInteractiveActionName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.InteractiveAction);
	}

	public static string GetGuildForgeDesc(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.GuildForgeDesc);
	}

	public static string GetGuildForgeName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.GuildForgeName);
	}

	public static string GetShanHeSheJiPointName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.ShanHeSheJiPointName);
	}

	public static string GetJingMaiName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.JingMaiName);
	}

	public static string GetJingMaiDesc(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.JingMaiDesc);
	}

	public static string GetMeridianAttrName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.MeridianAttrName);
	}

	public static string GetItemTitleName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.ItemTitleName);
	}

	public static string GetExchangeMethodTitle(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.exchangeMethodTitle);
	}

	public static string GetShopName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.shopName);
	}

	public static string GetlimitDesc(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.limitDesc);
	}

	public static string GetBindGoldQuestName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.activityName);
	}

	public static string GetBatlleSoulTitleName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.BatlleSoulTitleName);
	}

	public static string GetRechargeShopTypeName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.typeName);
	}

	public static string GetRechargeShopTypeDs(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.typeDsc);
	}

	public static string GetInfluenceName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.Desc1);
	}

	public static string GetInfluenceDesc(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.Desc2);
	}

	public static string GetEscortCartName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.name);
	}

	public static string GetPrestigeLevelName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.LevelName);
	}

	public static string GetPrestigeMainName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.MainName);
	}

	public static string GetPrestigeSubName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.SubName);
	}

	public static string GetLifeSkillName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.LifeSkill_Type);
	}

	public static string GetLifeSkillIconName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.LifeSkillIcon_Type);
	}

	public static string GeWenshiQuality(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.Quality);
	}

	public static string GeItemTianyi(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.ItemTianyi);
	}

	public static string GepositionName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.positionName);
	}

	public static string GetActName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.system);
	}

	public static string GetActTaskName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.reminder);
	}

	public static string GetLingShiAtt(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.describe);
	}

	public static string GetStateName(uint id)
	{
		return GetText(id, DESIGN_TEXT_TYPE.stateName);
	}

	public static string GetChannelName(ChannelType channelType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetText((ulong)(channelType + 10000));
	}

	public static string GetItemClass(uint itemClass)
	{
		return GetText(1000000 + itemClass);
	}

	public static string GetChequeTypeName(ChequeType chequeType)
	{
		return GetChequeTypeName((uint)chequeType);
	}

	public static string GetChequeTypeName(uint chequeType)
	{
		return GetText(4000000 + chequeType);
	}

	public static string GetCurrencyTypeName(CurrencyType currencyType)
	{
		return GetChequeTypeName(ObjectDef.CURRENCY2CHEQUE(currencyType));
	}

	public static string GetCurrencyTypeName(uint currencyType)
	{
		return GetCurrencyTypeName((CurrencyType)currencyType);
	}

	public static string GetQuestOfBar(uint questTypeID)
	{
		return GetText(questTypeID, DESIGN_TEXT_TYPE.OFQUEST_TRACE_BAR);
	}

	public static string GetItemFlagStr(ItemPrototype.Flags flag, Item m_itemInst)
	{
		bool flag2 = m_itemInst?.IsItemBinding() ?? false;
		StringBuilder builder = StringBuilderManager.Instance.GetBuilder();
		if (m_itemInst != null && !m_itemInst.isFakeItem)
		{
			builder.Append((m_itemInst.IsItemCanSell() && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Sell)).Append(",");
			builder.Append((m_itemInst.IsItemTransaction() && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Trade)).Append(",");
			builder.Append((flag.canDiscard && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Discard));
		}
		else
		{
			builder.Append((flag.canSell && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Sell)).Append(",");
			builder.Append((flag.isTransaction && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Trade)).Append(",");
			builder.Append((flag.canDiscard && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Discard));
		}
		return StringBuilderManager.Instance.FreeBuilder(builder);
	}

	public static string GetItemFlagStr(ItemPrototype.Flags flag, OpenType openType, Item m_itemInst)
	{
		bool flag2 = m_itemInst?.IsItemBinding() ?? false;
		StringBuilder builder = StringBuilderManager.Instance.GetBuilder();
		if (m_itemInst != null && !m_itemInst.isFakeItem)
		{
			builder.Append((m_itemInst.IsItemCanSell() && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Sell)).Append(",");
			builder.Append((m_itemInst.IsItemTransaction() && !TipsBase.HaveBtnFlag(openType, TipsFuncType.NotIsTransaction) && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Trade)).Append(",");
			builder.Append((flag.canDiscard && !TipsBase.HaveBtnFlag(openType, TipsFuncType.NotCanDiscard) && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Discard));
		}
		else
		{
			builder.Append((flag.canSell && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Sell)).Append(",");
			builder.Append((flag.isTransaction && !TipsBase.HaveBtnFlag(openType, TipsFuncType.NotIsTransaction) && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Trade)).Append(",");
			builder.Append((flag.canDiscard && !TipsBase.HaveBtnFlag(openType, TipsFuncType.NotCanDiscard) && !flag2) ? GetText4UI(Text4UI.TipsFlag_Can) : GetText4UI(Text4UI.TipsFlag_Cant)).Append(GetText4UI(Text4UI.TipsFlag_Discard));
		}
		return StringBuilderManager.Instance.FreeBuilder(builder);
	}

	public static string GetGuildTitleName(GUILD_TITLE title)
	{
		return GetText4UI((uint)(6241 + title + 1));
	}

	public static string UnpackStrIdOrStr(NetPacket pck)
	{
		pck.Read(out bool value);
		if (value)
		{
			pck.Read(out ulong value2);
			return GetText(value2);
		}
		pck.Read(out string value3);
		return value3;
	}
}

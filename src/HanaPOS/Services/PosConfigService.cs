using FirebirdSql.Data.FirebirdClient;
using HanaPOS.Models;

namespace HanaPOS.Services;

public class PosConfigService : IPosConfigService
{
    private readonly IDatabaseService _db;

    public PosConfigService(IDatabaseService db) => _db = db;

    public async Task<PosConfigItem?> GetByPosNoAsync(int posNo)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        try
        {
            return await GetByPosNoFullAsync(conn, posNo);
        }
        catch
        {
            try
            {
                return await GetByPosNoExtendedAsync(conn, posNo);
            }
            catch
            {
                return await GetByPosNoBasicAsync(conn, posNo);
            }
        }
    }

    public async Task SaveAsync(PosConfigItem config)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        if (config.Id == 0)
        {
            var id = await GetNextId(conn, "gen_pos_config_id");
            try
            {
                await using var cmd = new FbCommand(@"INSERT INTO pos_config (id, pos_no, printer_yn, cdp_yn, barcode_yn, vat_yn, dual_monitor_yn, resolution, sale_type,
                    fix_scanner_yn, kitchen_printer_yn, cdp_type, vat_rate, refund_type, touch_yn, margin_rate, scale_yn, scale_code, swf_file)
                    VALUES (@id, @no, @prn, @cdp, @bar, @vat, @dual, @res, @sale, @fix, @kit, @cdpt, @vrate, @refund, @touch, @margin, @scale, @scode, @swf)", conn);
                AddParamsFull(cmd, config, id);
                await cmd.ExecuteNonQueryAsync();
            }
            catch
            {
                await using var cmd = new FbCommand(@"INSERT INTO pos_config (id, pos_no, printer_yn, cdp_yn, barcode_yn, vat_yn, dual_monitor_yn, resolution, sale_type)
                    VALUES (@id, @no, @prn, @cdp, @bar, @vat, @dual, @res, @sale)", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@no", config.PosNo);
                cmd.Parameters.AddWithValue("@prn", config.PrinterYn ? 1 : 0);
                cmd.Parameters.AddWithValue("@cdp", config.CdpYn ? 1 : 0);
                cmd.Parameters.AddWithValue("@bar", config.BarcodeYn ? 1 : 0);
                cmd.Parameters.AddWithValue("@vat", config.VatYn ? 1 : 0);
                cmd.Parameters.AddWithValue("@dual", config.DualMonitorYn ? 1 : 0);
                cmd.Parameters.AddWithValue("@res", config.Resolution);
                cmd.Parameters.AddWithValue("@sale", config.SaleType);
                await cmd.ExecuteNonQueryAsync();
            }
        }
        else
        {
            try
            {
                await using var cmd = new FbCommand(@"UPDATE pos_config SET printer_yn=@prn, cdp_yn=@cdp, barcode_yn=@bar, vat_yn=@vat, dual_monitor_yn=@dual, resolution=@res, sale_type=@sale,
                    fix_scanner_yn=@fix, kitchen_printer_yn=@kit, cdp_type=@cdpt, vat_rate=@vrate, refund_type=@refund, touch_yn=@touch, margin_rate=@margin, scale_yn=@scale, scale_code=@scode, swf_file=@swf,
                    pos_type=@ptype, baudrate=@baud, kitchen_qty=@kqty, system_no=@sno, search_no=@srch, server_sca=@ssca, cd_credit=@cdcr, kitch_font=@kfont, hot_key=@hkey,
                    email_addr=@email, update_url=@uurl, asp_yn=@asp, c_code=@ccode, scale_val=@sval, scale_leng=@sleng, region=@region, announce_yn=@ann, saledate_type=@sdt, ready_mor=@rmor, queue_type=@qtype, barcoder=@barc, float_val=@fval, a_float_yn=@afloat,
                    n_add=@nadd, etc1=@etc1, etc2=@etc2, etc3=@etc3, safty_yn=@safty, cancel_re=@cre, detail_yn=@det, prn_logo_yn=@plogo, change_pr=@cpr,
                    grade1_cash_pct=@g1c, grade1_credit_pct=@g1cr, grade2_cash_pct=@g2c, grade2_credit_pct=@g2cr, grade3_cash_pct=@g3c, grade3_credit_pct=@g3cr,
                    senior_dc=@sdc, guam_style=@gst, or_no=@ono, backup_yn=@bup, m_pw=@mpw WHERE id=@id", conn);
                AddParamsUpdateFull(cmd, config);
                await cmd.ExecuteNonQueryAsync();
            }
            catch
            {
                try
                {
                    await using var cmd2 = new FbCommand(@"UPDATE pos_config SET printer_yn=@prn, cdp_yn=@cdp, barcode_yn=@bar, vat_yn=@vat, dual_monitor_yn=@dual, resolution=@res, sale_type=@sale,
                        fix_scanner_yn=@fix, kitchen_printer_yn=@kit, cdp_type=@cdpt, vat_rate=@vrate, refund_type=@refund, touch_yn=@touch, margin_rate=@margin, scale_yn=@scale, scale_code=@scode, swf_file=@swf WHERE id=@id", conn);
                    AddParamsUpdate(cmd2, config);
                    await cmd2.ExecuteNonQueryAsync();
                }
                catch
                {
                    await using var cmd3 = new FbCommand(@"UPDATE pos_config SET printer_yn=@prn, cdp_yn=@cdp, barcode_yn=@bar, vat_yn=@vat, dual_monitor_yn=@dual, resolution=@res, sale_type=@sale WHERE id=@id", conn);
                    cmd3.Parameters.AddWithValue("@prn", config.PrinterYn ? 1 : 0);
                    cmd3.Parameters.AddWithValue("@cdp", config.CdpYn ? 1 : 0);
                    cmd3.Parameters.AddWithValue("@bar", config.BarcodeYn ? 1 : 0);
                    cmd3.Parameters.AddWithValue("@vat", config.VatYn ? 1 : 0);
                    cmd3.Parameters.AddWithValue("@dual", config.DualMonitorYn ? 1 : 0);
                    cmd3.Parameters.AddWithValue("@res", config.Resolution);
                    cmd3.Parameters.AddWithValue("@sale", config.SaleType);
                    cmd3.Parameters.AddWithValue("@id", config.Id);
                    await cmd3.ExecuteNonQueryAsync();
                }
            }
        }
    }

    private static async Task<PosConfigItem?> GetByPosNoFullAsync(FbConnection conn, int posNo)
    {
        await using var cmd = new FbCommand("""
            SELECT id, pos_no, printer_yn, cdp_yn, barcode_yn, vat_yn, dual_monitor_yn, resolution, sale_type,
                fix_scanner_yn, kitchen_printer_yn, cdp_type, vat_rate, refund_type, touch_yn, margin_rate, scale_yn, scale_code, swf_file,
                pos_type, baudrate, kitchen_qty, system_no, search_no, server_sca, cd_credit, kitch_font, hot_key,
                email_addr, update_url, asp_yn, c_code, scale_val, scale_leng, region, announce_yn, saledate_type, ready_mor, queue_type, barcoder, float_val, a_float_yn,
                n_add, etc1, etc2, etc3, safty_yn, cancel_re, detail_yn, prn_logo_yn, change_pr,
                grade1_cash_pct, grade1_credit_pct, grade2_cash_pct, grade2_credit_pct, grade3_cash_pct, grade3_credit_pct,
                senior_dc, guam_style, or_no, backup_yn, m_pw
            FROM pos_config WHERE pos_no=@no
            """, conn);
        cmd.Parameters.AddWithValue("@no", posNo);
        await using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        var c = MapFromExtended(rd);
        if (rd.FieldCount <= 19) return c;
        c.PosType = rd.IsDBNull(19) ? "SAMSUNG" : rd.GetString(19);
        c.Baudrate = rd.IsDBNull(20) ? 9600 : rd.GetInt32(20);
        c.KitchenQty = rd.IsDBNull(21) ? 0 : rd.GetInt32(21);
        c.SystemNo = rd.IsDBNull(22) ? null : rd.GetString(22);
        c.SearchNo = rd.IsDBNull(23) ? null : rd.GetString(23);
        c.ServerSca = rd.IsDBNull(24) ? null : rd.GetString(24);
        c.CdCredit = rd.IsDBNull(25) ? null : rd.GetString(25);
        c.KitchFont = rd.IsDBNull(26) ? "X2" : rd.GetString(26);
        c.HotKey = rd.IsDBNull(27) ? null : rd.GetString(27);
        c.EmailAddr = rd.IsDBNull(28) ? null : rd.GetString(28);
        c.UpdateUrl = rd.IsDBNull(29) ? null : rd.GetString(29);
        c.AspYn = rd.FieldCount > 30 && !rd.IsDBNull(30) && rd.GetInt16(30) != 0;
        c.CCode = rd.FieldCount > 31 && !rd.IsDBNull(31) ? rd.GetString(31) : "99";
        c.ScaleVal = rd.FieldCount > 32 && !rd.IsDBNull(32) ? rd.GetString(32) : "20";
        c.ScaleLeng = rd.FieldCount > 33 && !rd.IsDBNull(33) ? rd.GetInt32(33) : 13;
        c.Region = rd.FieldCount > 34 && !rd.IsDBNull(34) ? rd.GetString(34) : null;
        c.AnnounceYn = rd.FieldCount > 35 && !rd.IsDBNull(35) && rd.GetInt16(35) != 0;
        c.SaledateType = rd.FieldCount > 36 && !rd.IsDBNull(36) ? rd.GetString(36) : "SystemDate";
        c.ReadyMor = rd.FieldCount > 37 && !rd.IsDBNull(37) ? rd.GetString(37) : null;
        c.QueueType = rd.FieldCount > 38 && !rd.IsDBNull(38) ? rd.GetString(38) : "NO";
        c.Barcoder = rd.FieldCount > 39 && !rd.IsDBNull(39) ? rd.GetString(39) : "240";
        c.FloatVal = rd.FieldCount > 40 && !rd.IsDBNull(40) ? rd.GetDecimal(40) : 1.23m;
        c.AFloatYn = rd.FieldCount > 41 && !rd.IsDBNull(41) && rd.GetInt16(41) != 0;
        c.NAdd = rd.FieldCount > 42 && !rd.IsDBNull(42) ? rd.GetString(42) : null;
        c.Etc1 = rd.FieldCount > 43 && !rd.IsDBNull(43) ? rd.GetString(43) : "Foodstamp";
        c.Etc2 = rd.FieldCount > 44 && !rd.IsDBNull(44) ? rd.GetString(44) : "WIC";
        c.Etc3 = rd.FieldCount > 45 && !rd.IsDBNull(45) ? rd.GetString(45) : "EBT";
        c.SaftyYn = rd.FieldCount > 46 && !rd.IsDBNull(46) && rd.GetInt16(46) != 0;
        c.CancelRe = rd.FieldCount > 47 && !rd.IsDBNull(47) ? rd.GetString(47) : null;
        c.DetailYn = rd.FieldCount > 48 && !rd.IsDBNull(48) && rd.GetInt16(48) != 0;
        c.PrnLogoYn = rd.FieldCount > 49 && !rd.IsDBNull(49) && rd.GetInt16(49) != 0;
        c.ChangePr = rd.FieldCount > 50 && !rd.IsDBNull(50) ? rd.GetString(50) : "CHG";
        c.Grade1CashPct = rd.FieldCount > 51 && !rd.IsDBNull(51) ? rd.GetDecimal(51) : 1;
        c.Grade1CreditPct = rd.FieldCount > 52 && !rd.IsDBNull(52) ? rd.GetDecimal(52) : 1;
        c.Grade2CashPct = rd.FieldCount > 53 && !rd.IsDBNull(53) ? rd.GetDecimal(53) : 1;
        c.Grade2CreditPct = rd.FieldCount > 54 && !rd.IsDBNull(54) ? rd.GetDecimal(54) : 1;
        c.Grade3CashPct = rd.FieldCount > 55 && !rd.IsDBNull(55) ? rd.GetDecimal(55) : 1;
        c.Grade3CreditPct = rd.FieldCount > 56 && !rd.IsDBNull(56) ? rd.GetDecimal(56) : 1;
        c.SeniorDc = rd.FieldCount > 57 && !rd.IsDBNull(57) ? rd.GetString(57) : "Y";
        c.GuamStyle = rd.FieldCount > 58 && !rd.IsDBNull(58) ? rd.GetString(58) : "N";
        c.OrNo = rd.FieldCount > 59 && !rd.IsDBNull(59) ? rd.GetString(59) : "Y";
        c.BackupYn = rd.FieldCount > 60 && !rd.IsDBNull(60) && rd.GetInt16(60) != 0;
        c.MPw = rd.FieldCount > 61 && !rd.IsDBNull(61) ? rd.GetString(61) : "#";
        return c;
    }

    private static PosConfigItem MapFromExtended(FbDataReader rd)
    {
        var fixScanner = rd.FieldCount > 9 && !rd.IsDBNull(9) ? rd.GetInt16(9) : (short)0;
        var kitchenPrn = rd.FieldCount > 10 && !rd.IsDBNull(10) ? rd.GetInt16(10) : (short)0;
        var cdpType = rd.FieldCount > 11 && !rd.IsDBNull(11) ? rd.GetString(11) : null;
        var vatRate = rd.FieldCount > 12 && !rd.IsDBNull(12) ? rd.GetDecimal(12) : 12m;
        var refundType = rd.FieldCount > 13 && !rd.IsDBNull(13) ? rd.GetString(13) : "All";
        var touchYn = rd.FieldCount > 14 && !rd.IsDBNull(14) ? rd.GetInt16(14) : (short)1;
        var marginRate = rd.FieldCount > 15 && !rd.IsDBNull(15) ? rd.GetDecimal(15) : 0m;
        var scaleYn = rd.FieldCount > 16 && !rd.IsDBNull(16) ? rd.GetInt16(16) : (short)0;
        var scaleCode = rd.FieldCount > 17 && !rd.IsDBNull(17) ? rd.GetString(17) : null;
        var swfFile = rd.FieldCount > 18 && !rd.IsDBNull(18) ? rd.GetString(18) : null;
        return new PosConfigItem
        {
            Id = rd.GetInt32(0), PosNo = rd.GetInt32(1), PrinterYn = rd.GetInt16(2) != 0, CdpYn = rd.GetInt16(3) != 0,
            BarcodeYn = rd.GetInt16(4) != 0, VatYn = rd.GetInt16(5) != 0, DualMonitorYn = rd.GetInt16(6) != 0,
            Resolution = rd.IsDBNull(7) ? "1024x768" : rd.GetString(7), SaleType = rd.IsDBNull(8) ? "RETAIL" : rd.GetString(8),
            FixScannerYn = fixScanner != 0, KitchenPrinterYn = kitchenPrn != 0, CdpType = cdpType, VatRate = vatRate,
            RefundType = refundType, TouchYn = touchYn != 0, MarginRate = marginRate, ScaleYn = scaleYn != 0,
            ScaleCode = scaleCode, SwfFile = swfFile
        };
    }

    private static async Task<PosConfigItem?> GetByPosNoExtendedAsync(FbConnection conn, int posNo)
    {
        await using var cmd = new FbCommand("""
            SELECT id, pos_no, printer_yn, cdp_yn, barcode_yn, vat_yn, dual_monitor_yn, resolution, sale_type,
                fix_scanner_yn, kitchen_printer_yn, cdp_type, vat_rate, refund_type, touch_yn, margin_rate, scale_yn, scale_code, swf_file
            FROM pos_config WHERE pos_no=@no
            """, conn);
        cmd.Parameters.AddWithValue("@no", posNo);
        await using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        return MapFromExtended(rd);
    }

    private static async Task<PosConfigItem?> GetByPosNoBasicAsync(FbConnection conn, int posNo)
    {
        await using var cmd = new FbCommand("SELECT id, pos_no, printer_yn, cdp_yn, barcode_yn, vat_yn, dual_monitor_yn, resolution, sale_type FROM pos_config WHERE pos_no=@no", conn);
        cmd.Parameters.AddWithValue("@no", posNo);
        await using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        return new PosConfigItem
        {
            Id = rd.GetInt32(0), PosNo = rd.GetInt32(1), PrinterYn = rd.GetInt16(2) != 0, CdpYn = rd.GetInt16(3) != 0,
            BarcodeYn = rd.GetInt16(4) != 0, VatYn = rd.GetInt16(5) != 0, DualMonitorYn = rd.GetInt16(6) != 0,
            Resolution = rd.IsDBNull(7) ? "1024x768" : rd.GetString(7), SaleType = rd.IsDBNull(8) ? "RETAIL" : rd.GetString(8)
        };
    }

    private static void AddParamsFull(FbCommand cmd, PosConfigItem config, int id)
    {
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@no", config.PosNo);
        cmd.Parameters.AddWithValue("@prn", config.PrinterYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@cdp", config.CdpYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@bar", config.BarcodeYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@vat", config.VatYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@dual", config.DualMonitorYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@res", config.Resolution);
        cmd.Parameters.AddWithValue("@sale", config.SaleType);
        cmd.Parameters.AddWithValue("@fix", config.FixScannerYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@kit", config.KitchenPrinterYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@cdpt", (object?)config.CdpType ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@vrate", config.VatRate);
        cmd.Parameters.AddWithValue("@refund", config.RefundType);
        cmd.Parameters.AddWithValue("@touch", config.TouchYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@margin", config.MarginRate);
        cmd.Parameters.AddWithValue("@scale", config.ScaleYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@scode", (object?)config.ScaleCode ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@swf", (object?)config.SwfFile ?? DBNull.Value);
    }

    private static void AddParamsUpdate(FbCommand cmd, PosConfigItem config)
    {
        cmd.Parameters.AddWithValue("@prn", config.PrinterYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@cdp", config.CdpYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@bar", config.BarcodeYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@vat", config.VatYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@dual", config.DualMonitorYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@res", config.Resolution);
        cmd.Parameters.AddWithValue("@sale", config.SaleType);
        cmd.Parameters.AddWithValue("@fix", config.FixScannerYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@kit", config.KitchenPrinterYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@cdpt", (object?)config.CdpType ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@vrate", config.VatRate);
        cmd.Parameters.AddWithValue("@refund", config.RefundType);
        cmd.Parameters.AddWithValue("@touch", config.TouchYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@margin", config.MarginRate);
        cmd.Parameters.AddWithValue("@scale", config.ScaleYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@scode", (object?)config.ScaleCode ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@swf", (object?)config.SwfFile ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", config.Id);
    }

    private static void AddParamsUpdateFull(FbCommand cmd, PosConfigItem config)
    {
        AddParamsUpdate(cmd, config);
        cmd.Parameters.AddWithValue("@ptype", config.PosType ?? "SAMSUNG");
        cmd.Parameters.AddWithValue("@baud", config.Baudrate);
        cmd.Parameters.AddWithValue("@kqty", config.KitchenQty);
        cmd.Parameters.AddWithValue("@sno", (object?)config.SystemNo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@srch", (object?)config.SearchNo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ssca", (object?)config.ServerSca ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cdcr", (object?)config.CdCredit ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@kfont", config.KitchFont ?? "X2");
        cmd.Parameters.AddWithValue("@hkey", (object?)config.HotKey ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object?)config.EmailAddr ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@uurl", (object?)config.UpdateUrl ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@asp", config.AspYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@ccode", config.CCode ?? "99");
        cmd.Parameters.AddWithValue("@sval", config.ScaleVal ?? "20");
        cmd.Parameters.AddWithValue("@sleng", config.ScaleLeng);
        cmd.Parameters.AddWithValue("@region", (object?)config.Region ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ann", config.AnnounceYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@sdt", config.SaledateType ?? "SystemDate");
        cmd.Parameters.AddWithValue("@rmor", (object?)config.ReadyMor ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@qtype", config.QueueType ?? "NO");
        cmd.Parameters.AddWithValue("@barc", config.Barcoder ?? "240");
        cmd.Parameters.AddWithValue("@fval", config.FloatVal);
        cmd.Parameters.AddWithValue("@afloat", config.AFloatYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@nadd", (object?)config.NAdd ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@etc1", (object?)config.Etc1 ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@etc2", (object?)config.Etc2 ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@etc3", (object?)config.Etc3 ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@safty", config.SaftyYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@cre", (object?)config.CancelRe ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@det", config.DetailYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@plogo", config.PrnLogoYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@cpr", config.ChangePr ?? "CHG");
        cmd.Parameters.AddWithValue("@g1c", config.Grade1CashPct);
        cmd.Parameters.AddWithValue("@g1cr", config.Grade1CreditPct);
        cmd.Parameters.AddWithValue("@g2c", config.Grade2CashPct);
        cmd.Parameters.AddWithValue("@g2cr", config.Grade2CreditPct);
        cmd.Parameters.AddWithValue("@g3c", config.Grade3CashPct);
        cmd.Parameters.AddWithValue("@g3cr", config.Grade3CreditPct);
        cmd.Parameters.AddWithValue("@sdc", config.SeniorDc ?? "Y");
        cmd.Parameters.AddWithValue("@gst", config.GuamStyle ?? "N");
        cmd.Parameters.AddWithValue("@ono", config.OrNo ?? "Y");
        cmd.Parameters.AddWithValue("@bup", config.BackupYn ? 1 : 0);
        cmd.Parameters.AddWithValue("@mpw", config.MPw ?? "#");
    }

    public async Task<ReceiptTitleItem?> GetReceiptTitleAsync()
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand("SELECT FIRST 1 id, title1, title2, address, tel FROM receipt_titles", conn);
        await using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        return new ReceiptTitleItem
        {
            Id = rd.GetInt32(0),
            Title1 = rd.GetString(1),
            Title2 = rd.GetString(2),
            Address = rd.IsDBNull(3) ? null : rd.GetString(3),
            Tel = rd.IsDBNull(4) ? null : rd.GetString(4)
        };
    }

    public async Task SaveReceiptTitleAsync(ReceiptTitleItem item)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        if (item.Id == 0)
        {
            var id = await GetNextId(conn, "gen_receipt_titles_id");
            await using var cmd = new FbCommand("INSERT INTO receipt_titles (id, title1, title2, address, tel) VALUES (@id, @t1, @t2, @addr, @tel)", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@t1", item.Title1);
            cmd.Parameters.AddWithValue("@t2", item.Title2);
            cmd.Parameters.AddWithValue("@addr", (object?)item.Address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tel", (object?)item.Tel ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }
        else
        {
            await using var cmd = new FbCommand("UPDATE receipt_titles SET title1=@t1, title2=@t2, address=@addr, tel=@tel WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@t1", item.Title1);
            cmd.Parameters.AddWithValue("@t2", item.Title2);
            cmd.Parameters.AddWithValue("@addr", (object?)item.Address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tel", (object?)item.Tel ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", item.Id);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    private static async Task<int> GetNextId(FbConnection conn, string gen)
    {
        await using var cmd = new FbCommand($"SELECT GEN_ID({gen}, 1) FROM RDB$DATABASE", conn);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }
}

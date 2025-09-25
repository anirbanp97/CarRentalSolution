using Application.DTOs;
using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly SqlHelper _db;

        public VehicleRepository(SqlHelper db)
        {
            _db = db;
        }

        public List<VehicleDto> GetVehicleList()
        {
            var dt = _db.ExecuteDataTable("sp_GetVehicleStock");
            var list = new List<VehicleDto>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new VehicleDto
                {
                    VehicleID = Convert.ToInt32(row["VehicleID"]),
                    VehicleName = row["VehicleName"].ToString() ?? "",
                    VehicleType = Convert.ToChar(row["VehicleType"])
                });
            }

            return list;
        }

        public List<VehicleInfoDto> GetVehicleStock()
        {
            var dt = _db.ExecuteDataTable("sp_GetVehicleStock");
            var list = new List<VehicleInfoDto>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new VehicleInfoDto
                {
                    VehicleID = Convert.ToInt32(row["VehicleID"]),
                    VehicleName = row["VehicleName"].ToString() ?? "",
                    VehicleType = Convert.ToChar(row["VehicleType"]),
                    NumberOfVehicle = Convert.ToInt32(row["TotalCount"])
                });
            }

            return list;
        }

        public VehicleDto? GetVehicleById(int vehicleId)
        {
            var dt = _db.ExecuteDataTable("sp_GetVehicleById",
                new SqlParameter("@VehicleID", vehicleId));

            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return new VehicleDto
            {
                VehicleID = Convert.ToInt32(row["VehicleID"]),
                VehicleName = row["VehicleName"].ToString() ?? "",
                VehicleType = Convert.ToChar(row["VehicleType"])
            };
        }

        public bool AddVehicleInfo(int vehicleId, int number)
        {
            var rows = _db.ExecuteNonQuery("sp_AddVehicleInfo",
                new SqlParameter("@VehicleID", vehicleId),
                new SqlParameter("@NumberOfVehicle", number));
            return rows > 0;
        }

        public bool UpdateVehicleInfo(int registerId, int number)
        {
            var rows = _db.ExecuteNonQuery("sp_UpdateVehicleInfo",
                new SqlParameter("@RegisterID", registerId),
                new SqlParameter("@NumberOfVehicle", number));
            return rows > 0;
        }

        public bool DeleteVehicleInfo(int registerId)
        {
            var rows = _db.ExecuteNonQuery("sp_DeleteVehicleInfo",
                new SqlParameter("@RegisterID", registerId));
            return rows > 0;
        }

        public bool DecrementVehicleStock(int vehicleId)
        {
            var rows = _db.ExecuteNonQuery("sp_RequestVehicle",
                new SqlParameter("@VehicleID", vehicleId));
            return rows > 0;
        }
    }
}

/* Bounded compiled-runtime regressions; private data and output paths supplied by caller. */
#include "core/state_dump.c"
#include "entity/pathfinding.h"
#include "platform/pc_options.h"
#include <stdio.h>
#include <stdlib.h>
extern int eb_platform_main(int,char**);
extern int16_t callroutine_dispatch(uint32_t,int16_t,int16_t,uint16_t,uint16_t*);
#define CHECK(x) do { if (!(x)) { fprintf(stderr,"FAIL %d: %s\n",__LINE__,#x); return 10; } } while(0)

int main(int argc,char **argv) {
 CHECK(argc==3||argc==4);
 char *boot[]={"fixture","--assets",argv[1],"--session-dir",argv[2],"--allow-redux-development","--headless","--frames","1","--inspect-shuffle"};
 CHECK(!eb_platform_main(10,boot));
 if(argc==4) {
  CHECK(state_dump_load_slots());CHECK(state_dump_roundtrip_test());
  puts("PASS previous-release quicksave loads and re-saves without conversion");return 0;
 }
 entity_system_init();window_system_init();ow.entity_fade_entity=-1;
 game_state.party_count=game_state.player_controlled_party_count=1;
 game_state.party_members[0]=game_state.party_order[0]=1;
 party_characters[0].level=20;
 memset(party_characters[0].afflictions,0,sizeof(party_characters[0].afflictions));
 pc_options.no_homesickness=0;
 unsigned hit=0;
 for(unsigned i=0;i<4096&&!hit;i++) hit=attempt_homesickness();
 CHECK(hit==1);
 CHECK(party_characters[0].afflictions[STATUS_GROUP_HOMESICKNESS]==STATUS_5_HOMESICK);
 CHECK(party_characters[0].afflictions[STATUS_GROUP_SHIELD]==0);
 memset(party_characters[0].afflictions,0,sizeof(party_characters[0].afflictions));
 pc_options.no_homesickness=1;
 for(unsigned i=0;i<256;i++) CHECK(!attempt_homesickness());
 CHECK(!party_characters[0].afflictions[STATUS_GROUP_HOMESICKNESS]);
 puts("PASS homesickness sets only the correct status; disable option remains effective");

 bt.battler_target_flags=0;
 battle_target_battler(0); battle_target_battler(31);
 CHECK(bt.battler_target_flags==0x80000001u);
 bt.battler_target_flags=4;
 battle_target_battler(32); battle_target_battler(65535);
 CHECK(bt.battler_target_flags==4);
 puts("PASS valid battle-target bits and invalid Auto Fight sentinel");

 entity_system_init();
 memset(ml.loaded_collision_tiles,0,sizeof(ml.loaded_collision_tiles));
 entities.script_table[1]=0;entities.pathfinding_states[1]=-1;
 entities.abs_x[1]=entities.abs_y[1]=2048;entities.sizes[1]=0;
 ert.current_entity_slot=1;
 memset(ert.delivery_paths,0xA5,DELIVERY_PATH_SLOTS_SIZE);
 CHECK(pathfind_to_current_entity()==0);
 CHECK(ert.entity_path_points[1]>=PATHFINDING_OUTPUT_BASE);
 CHECK(ert.entity_path_point_counts[1]>=2);
 for(unsigned i=0;i<DELIVERY_PATH_SLOTS_SIZE;i++) CHECK(ert.delivery_paths[i]==0xA5);
 /* Exercise the real reverse-copy consumer: without the split, slot zero
  * overwrites its own path while reversing it. */
 unsigned count=ert.entity_path_point_counts[1]-1;
 if(count>DELIVERY_PATH_SLOT_POINTS)count=DELIVERY_PATH_SLOT_POINTS;
 uint8_t expected[DELIVERY_PATH_SLOT_SIZE];
 for(unsigned i=0;i<count;i++) memcpy(expected+4*i,ert.delivery_paths+ert.entity_path_points[1]+4*(ert.entity_path_point_counts[1]-2-i),4);
 entities.pathfinding_states[1]=-1;
 uint16_t pc=0;scripts.tempvar[0]=0;CHECK(callroutine_dispatch(0xC0C251,1,0,0,&pc)==0);
 CHECK(!memcmp(expected,ert.delivery_paths,count*4));
 uint8_t saved[DELIVERY_PATH_SLOTS_SIZE];memcpy(saved,ert.delivery_paths,sizeof saved);
 entities.pathfinding_states[1]=-1;entities.abs_x[1]+=32;
 CHECK(pathfind_to_current_entity()==0);
 CHECK(!memcmp(saved,ert.delivery_paths,sizeof saved));
 puts("PASS generated courier path, reverse-copy and later pathfinding preserve delivery slots");

 /* Restore the clean loaded state for save checks, then use isolated phone saves. */
 CHECK(state_dump_roundtrip_test());
 CHECK(state_dump_perturb_test());
 CHECK(state_dump_reject_test());
 /* Companion expands the menu to 80 entries; upstream's literal 24 would
  * wrongly reject a valid Keys/expanded-menu quicksave. */
 win.windows[0].menu_count=MAX_MENU_ITEMS;
 CHECK(state_dump_roundtrip_test());
 win.windows[0].menu_count=0;
 StateSection table[MAX_SECTIONS];int n=build_section_table(table);
 CHECK(write_slot(1,1));
 int rng=find_section(table,n,SECTION_RNG);CHECK(rng>=0);
 /* Missing and duplicate required sections must not half-apply. */
 StateSection removed=table[rng];table[rng]=table[n-1];
 CHECK(write_slot_table(0,1,table,n-1));table[rng]=removed;
 scribble_direct_sections(table,n,0xA5);
 CHECK(!read_slot(0)&&direct_sections_hold(table,n,0xA5));CHECK(read_slot(1));
 CHECK(n<MAX_SECTIONS);table[n]=table[rng];CHECK(write_slot_table(0,1,table,n+1));
 scribble_direct_sections(table,n,0xA5);
 CHECK(!read_slot(0)&&direct_sections_hold(table,n,0xA5));CHECK(read_slot(1));
 /* Invalid dispatch ID with a valid stack depth and checksum. */
 g_mode_stack.mode[0]=GAME_MODE_COUNT;CHECK(write_slot(0,1));
 scribble_direct_sections(table,n,0xA5);
 CHECK(!read_slot(0)&&direct_sections_hold(table,n,0xA5));CHECK(read_slot(1));
 /* Boundary overrun of the reconstituted window tilemap pointer. */
 win.windows[0].content_tilemap_size=2;
 win.windows[0].content_tilemap_offset=WINDOW_TILEMAP_POOL_SIZE-1;
 CHECK(write_slot(0,1));scribble_direct_sections(table,n,0xA5);
 CHECK(!read_slot(0)&&direct_sections_hold(table,n,0xA5));CHECK(read_slot(1));
 win.windows[0].menu_count=MAX_MENU_ITEMS+1;CHECK(write_slot(0,1));
 scribble_direct_sections(table,n,0xA5);
 CHECK(!read_slot(0)&&direct_sections_hold(table,n,0xA5));CHECK(read_slot(1));
 puts("PASS quicksave round-trip, cold restore and malformed layout/index rejection leave live state intact");
 party_characters[0].level=20;party_characters[0].items[0]=42;
 CHECK(save_game(0));party_characters[0].level=1;party_characters[0].items[0]=0;
 CHECK(load_game(0));CHECK(party_characters[0].level==20&&party_characters[0].items[0]==42);
 puts("PASS normal-save round-trip retains level and inventory");
 return 0;
}


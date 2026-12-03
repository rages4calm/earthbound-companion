/* Runs real compiled miner handoff and theater manager scripts in isolation. */
#include "game/display_text.c"
#include "game/map_loader.h"
#include "entity/entity.h"
#include "platform/pc_options.h"
#include <stdio.h>
extern int eb_platform_main(int,char**);
#define CHECK(x) do{if(!(x)){fprintf(stderr,"FAIL %d: %s\n",__LINE__,#x);return 10;}}while(0)
static int selected_char;
static int run(const uint8_t *entry,size_t size){
 ModeState init={0};dt_setup_init(&init,entry,size);memset(&g_mode_stack,0,sizeof(g_mode_stack));mode_push(GAME_MODE_DISPLAY_TEXT,&init);
 for(unsigned tick=0;tick<10000&&g_mode_stack.depth;tick++){
  unsigned d=g_mode_stack.depth-1,mode=g_mode_stack.mode[d];
  if(mode==GAME_MODE_TEXT_PROMPT||mode==GAME_MODE_TEXT_DELAY){mode_pop(0);continue;}
  if(mode==GAME_MODE_CHAR_SELECT){CharSelectState *cs=&g_mode_stack.state[d].char_select;if(cs->phase==CSP_INIT)cs->current_index=selected_char-1;if(cs->phase==CSP_INPUT){set_argument_memory(cs->saved_argument_memory);mode_pop(selected_char);continue;}}
  if(mode==GAME_MODE_SELECTION_MENU){mode_pop(3);continue;}
  set_instant_printing();StepResult r=mode_dispatch_step(mode,&g_mode_stack.state[d]);if(r.kind==STEP_PUSH)mode_push(r.push_mode,r.push_init);else if(r.kind==STEP_POP)mode_pop(r.pop_result);
 }
 if(g_mode_stack.depth)fprintf(stderr,"Blocked mode=%u depth=%u\n",g_mode_stack.mode[g_mode_stack.depth-1],g_mode_stack.depth);
 return !g_mode_stack.depth;
}
int main(int argc,char**argv){
 char*boot[]={"fixture","--assets",argv[1],"--session-dir",argv[2],"--allow-redux-development","--headless","--frames","1","--inspect-shuffle"};CHECK(!eb_platform_main(10,boot));
 CHECK(maternalbound_enabled()); /* This fixture uses compiled Redux label addresses. */
 text_system_init();display_text_init();window_system_init();entity_system_init();map_loader_init();pc_options.instant_text=1;
 game_state.party_count=game_state.player_controlled_party_count=3;for(int i=0;i<3;i++)game_state.party_members[i]=game_state.party_order[i]=i+1;
 for(int reverse=0;reverse<2;reverse++)for(int who=1;who<=3;who++){
  selected_char=who;
  for(int i=0;i<3;i++)memset(party_characters[i].items,0,ITEM_INVENTORY_SIZE);
  party_characters[who-1].items[0]=90;party_characters[who-1].items[1]=90;
  party_characters[who-1].items[2]=90; /* Hamburger */
  for(int f=1;f<1024;f++)event_flag_clear(f);
  if(reverse)event_flag_set(607);
  close_all_windows();create_window(WINDOW_TEXT_STANDARD);set_working_memory(who);set_argument_memory(3);
  TextBlock *block=NULL;const uint8_t *entry=resolve_text_addr(0xC6044C,&block);CHECK(entry&&block);
  size_t size=block->size-(size_t)(entry-block->data);CHECK(run(entry,size));
  printf("MINER who=%d fed=%d item=%u\n",who,event_flag_get(137),party_characters[who-1].items[2]);
  CHECK(event_flag_get(137));CHECK(party_characters[who-1].items[2]==0);
  close_all_windows();create_window(WINDOW_TEXT_STANDARD);
  entry=resolve_text_addr(reverse?0xC99C53:0xC6D19C,&block);CHECK(entry&&block);size=block->size-(size_t)(entry-block->data);
  CHECK(run(entry,size));printf("MANAGER flag607=%d opened=%d\n",event_flag_get(607),event_flag_get(174));CHECK(event_flag_get(174));
 }
 const uint8_t *sectors=ASSET_DATA(ASSET_DATA_GLOBAL_MAP_TILESETPALETTE_DATA_BIN),*tilesets=ASSET_DATA(ASSET_DATA_TILESET_TABLE_BIN);
 unsigned sector=0;for(;sector<2560;sector++){unsigned combo=sectors[sector]>>3;if((tilesets[combo*2]|tilesets[combo*2+1]<<8)==8)break;}
 CHECK(sector<2560);ow.current_teleport_destination_x=ow.current_teleport_destination_y=0;
 event_flag_clear(174);load_map_at_sector(sector%32,sector/32);
 uint8_t closed[32*27];memcpy(closed,arrangement_buffer,sizeof(closed));
 uint16_t closed_collision[27];memcpy(closed_collision,ml.tile_collision_buffer,sizeof(closed_collision));
 event_flag_set(174);load_map_at_sector(sector%32,sector/32);
 CHECK(memcmp(closed,arrangement_buffer,sizeof(closed)));CHECK(memcmp(closed_collision,ml.tile_collision_buffer,sizeof(closed_collision)));
 event_flag_clear(174);load_map_at_sector(sector%32,sector/32);CHECK(!memcmp(closed,arrangement_buffer,sizeof(closed)));
 puts("PASS six real compiled miner routes (menu choices supplied), both event orders, three donors, desert entrance tile/collision flag refresh. Full walking route not tested.");return 0;
}
